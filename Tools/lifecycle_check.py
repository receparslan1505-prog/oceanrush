"""Offline launch, lock, process death and save-upgrade check (OR-108).

    python Tools/lifecycle_check.py --dry-run
    python Tools/lifecycle_check.py --apk Builds/OceanRush.apk

Does not uninstall or clear game data. Emulator-only unless --allow-device.
"""
from __future__ import annotations

import argparse
import datetime
import json
import sys
import tempfile
import time
from pathlib import Path

sys.dont_write_bytecode = True
sys.path.insert(0, str(Path(__file__).resolve().parent))
import emulator_regression as er

ROOT = Path(__file__).resolve().parents[1]
PACKAGE = er.PACKAGE
SAVE_NAME = 'oceanrush.json'
REMOTE_SAVE = f'/sdcard/Android/data/{PACKAGE}/files/{SAVE_NAME}'
V1 = '{"version":1,"record":70,"unlocked":3}'


class LifecycleAdb(er.DryAdb):
    def __init__(self):
        super().__init__('emulator-5554')
        self.files = {REMOTE_SAVE: '{"version":3,"record":70,"unlocked":3}'}

    def run(self, *args, check=True, binary=False, timeout=120, device=True):
        a = [str(x) for x in args]
        self.log.append(' '.join(['adb'] + (['-s', self.serial] if device else []) + a))
        if a == ['devices']:
            return f'List of devices attached\n{self.serial}\tdevice\n'
        if a[:3] == ['shell', 'wm', 'size']:
            return f'Physical size: {er.HEIGHT}x{er.WIDTH}\n'
        if 'resolve-activity' in a:
            return f'{PACKAGE}/com.unity3d.player.UnityPlayerActivity\n'
        if a[:2] == ['shell', 'pidof']:
            return '4242\n'
        if a[:1] == ['install']:
            return 'Success\n'
        if a[:1] == ['logcat']:
            return '12-28 12:00:00.000  4242  4260 I Unity   : dry run\n'
        if a[:2] == ['shell', 'cat'] and SAVE_NAME in a[-1]:
            return self.files.get(REMOTE_SAVE, V1)
        if a[:1] == ['push']:
            self.files[a[2] if len(a) > 2 else REMOTE_SAVE] = Path(a[1]).read_text(encoding='utf-8') if Path(a[1]).is_file() else V1
            if SAVE_NAME in (a[-1] if a else ''):
                self.files[REMOTE_SAVE] = '{"version":3,"record":70,"unlocked":3}'
            return ''
        if a[:2] == ['shell', 'am']:
            return ''
        if a[:2] == ['shell', 'input']:
            return ''
        if a[:2] == ['exec-out', 'screencap']:
            return super().run(*args, check=check, binary=binary, timeout=timeout, device=device)
        return b'' if binary else ''


def steps(adb, apk, dry, launch_wait):
    log = []
    def note(name, detail=''):
        log.append({'step': name, 'detail': detail})

    listing = adb.run('devices', device=False)
    note('connect', listing.splitlines()[-1] if listing else '')
    if apk:
        out = adb.run('install', '-r', apk, timeout=600)
        note('install', out.strip())
    adb.run('shell', 'am', 'force-stop', PACKAGE)
    resolved = adb.run('shell', 'cmd', 'package', 'resolve-activity', '--brief', PACKAGE).strip().splitlines()
    activity = resolved[-1].strip() if resolved else ''
    adb.run('shell', 'am', 'start', '-W', '-n', activity)
    if not dry:
        time.sleep(launch_wait)
    pid = adb.run('shell', 'pidof', PACKAGE, check=False).strip()
    note('cold-start', pid)

    adb.run('shell', 'input', 'keyevent', '26')
    if not dry:
        time.sleep(2)
    adb.run('shell', 'input', 'keyevent', '224')
    adb.run('shell', 'input', 'keyevent', '82')
    if not dry:
        time.sleep(2)
    note('screen-lock', adb.run('shell', 'pidof', PACKAGE, check=False).strip())

    adb.run('shell', 'am', 'kill', PACKAGE)
    if not dry:
        time.sleep(1)
    adb.run('shell', 'am', 'start', '-W', '-n', activity)
    if not dry:
        time.sleep(launch_wait)
    note('process-death', adb.run('shell', 'pidof', PACKAGE, check=False).strip())

    save = adb.run('shell', 'cat', REMOTE_SAVE, check=False)
    note('save-after-kill', save[:120])

    tmp = Path(tempfile.gettempdir()) / 'oceanrush-v1.json'
    tmp.write_text(V1, encoding='utf-8')
    adb.run('push', str(tmp), REMOTE_SAVE)
    adb.run('shell', 'am', 'force-stop', PACKAGE)
    adb.run('shell', 'am', 'start', '-W', '-n', activity)
    if not dry:
        time.sleep(launch_wait)
    upgraded = adb.run('shell', 'cat', REMOTE_SAVE, check=False)
    note('save-upgrade', upgraded[:160])
    return log, pid, upgraded


def write_report(out: Path, report: dict):
    out.mkdir(parents=True, exist_ok=True)
    (out / 'report.json').write_text(json.dumps(report, ensure_ascii=False, indent=2), encoding='utf-8')
    lines = ['# Ocean Rush çevrimdışı yaşam döngüsü', '',
             f'- Durum: {report["status"]}',
             f'- Kuru çalıştırma: {"evet" if report["dry_run"] else "hayır"}',
             f'- Cihaz: {report.get("device") or "-"}',
             f'- Adım sayısı: {len(report["steps"])}']
    for s in report['steps']:
        lines.append(f'- {s["step"]}: {s["detail"]}')
    (out / 'report.md').write_text('\n'.join(lines) + '\n', encoding='utf-8')


def main(argv=None) -> int:
    ap = argparse.ArgumentParser(description='Ocean Rush offline lifecycle check')
    ap.add_argument('--dry-run', action='store_true')
    ap.add_argument('--apk', help='optional APK to reinstall')
    ap.add_argument('--adb', help='path to adb')
    ap.add_argument('--serial', help='emulator serial')
    ap.add_argument('--allow-device', action='store_true')
    ap.add_argument('--out')
    ap.add_argument('--lock-wait', type=float, default=0)
    ap.add_argument('--launch-wait', type=float, default=12)
    a = ap.parse_args(argv)

    if not a.dry_run and a.apk and not Path(a.apk).is_file():
        ap.error('APK path is missing')

    stamp = datetime.datetime.now().strftime('%Y%m%d-%H%M%S')
    out = Path(a.out) if a.out else ROOT / 'Logs/lifecycle-check' / (stamp + ('-dry' if a.dry_run else ''))
    out.mkdir(parents=True, exist_ok=True)
    report = {'status': 'failed', 'dry_run': a.dry_run, 'apk': a.apk or '',
              'started': datetime.datetime.now().isoformat(timespec='seconds'),
              'device': '', 'steps': [], 'crashes': []}
    lock = er.EmulatorLock(out / er.LOCK_NAME if a.dry_run else er.lock_path(), a.lock_wait)
    try:
        with lock:
            if a.dry_run:
                adb = LifecycleAdb()
            else:
                adb = er.Adb(er.find_adb(a.adb), a.serial)
                tour = er.Tour(adb, er.Layout(), out, dry=False, launch_wait=a.launch_wait)
                tour.connect(allow_device=a.allow_device)
            log, pid, upgraded = steps(adb, a.apk, a.dry_run, a.launch_wait)
            report['steps'] = log
            report['device'] = getattr(adb, 'serial', '')
            report['pid'] = pid
            report['upgraded'] = upgraded
            logcat = adb.run('logcat', '-d', check=False)
            report['crashes'], report['errors'] = er.scan_logcat(logcat, pid)
            forbidden = [c for c in adb.log if any(x in c for x in ('uninstall', 'pm clear'))]
            if forbidden:
                raise er.Failure(f'destructive command: {forbidden[0]}')
            if a.dry_run:
                report['status'] = 'dry-run'
            elif report['crashes']:
                report['status'] = 'failed'
            else:
                report['status'] = 'passed'
    except er.Failure as e:
        report['failure'] = str(e)
        report['status'] = 'failed'
    write_report(out, report)
    if not a.dry_run and report['status'] != 'passed':
        return 1
    return 0 if report['status'] in ('passed', 'dry-run') else 1


if __name__ == '__main__':
    sys.exit(main())
