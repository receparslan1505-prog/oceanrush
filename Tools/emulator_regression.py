"""Android emulator regression tour for Ocean Rush.

Installs an APK over the existing app, opens the game, visits the main menu and
several modes with adb shell input tap/swipe, takes screenshots, scans logcat for
crashes, collects bay-last-run.txt and writes a summary report.

    python Tools/emulator_regression.py Builds/OceanRush-0.11.0.apk
    python Tools/emulator_regression.py --dry-run

Game data is never cleared or uninstalled.
"""
import argparse
import datetime
import json
import os
import re
import shutil
import struct
import subprocess
import sys
import tempfile
import time
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
RUNTIME = ROOT / 'Assets/_OceanRush/Runtime'
PACKAGE = 'com.oceanrush.prototype'
WIDTH, HEIGHT = 2400, 1080
LAST_RUN = f'/sdcard/Android/data/{PACKAGE}/files/bay-last-run.txt'
LOCK_NAME = 'oceanrush-emulator.lock'
MODE_COURSES = {'endless': -1, 'sprint': -2, 'practice': -3, 'explore': -4}

NUM = r'(-?\d*\.?\d+)f?'
RECT = rf'{NUM}\s*,\s*{NUM}\s*,\s*{NUM}\s*,\s*{NUM}'

CRASH_PATTERNS = [
    re.compile(r'FATAL EXCEPTION'),
    re.compile(r'Fatal signal \d+'),
    re.compile(r'ANR in ' + re.escape(PACKAGE)),
    re.compile(r'Process ' + re.escape(PACKAGE) + r' .*has died'),
    re.compile(r'am_crash.*' + re.escape(PACKAGE)),
]
ERROR_PATTERN = re.compile(r'\b\w+Exception\b')


class Failure(RuntimeError):
    pass


def lock_path():
    return Path(os.environ.get('TEMP') or tempfile.gettempdir()) / LOCK_NAME


class EmulatorLock:
    """Exclusive lock file shared by every tool that drives the emulator."""

    def __init__(self, path, wait=0.0, poll=2.0):
        self.path, self.wait, self.poll = Path(path), wait, poll
        self.token = f'{os.getpid()} {time.time():.0f} emulator_regression'

    def __enter__(self):
        end = time.monotonic() + self.wait
        while True:
            try:
                fd = os.open(self.path, os.O_CREAT | os.O_EXCL | os.O_WRONLY)
                break
            except (FileExistsError, PermissionError):
                if not self.path.exists():
                    raise
                if time.monotonic() >= end:
                    raise Failure(f'Emulator lock is held: {self.path}')
                time.sleep(self.poll)
        with os.fdopen(fd, 'w', encoding='utf-8') as f:
            f.write(self.token)
        return self

    def __exit__(self, *exc):
        try:
            if self.path.read_text(encoding='utf-8') == self.token:
                self.path.unlink()
        except FileNotFoundError:
            pass


def find(pattern, text, what):
    m = re.search(pattern, text)
    if not m:
        raise Failure(f'Layout not found: {what}')
    return m


def rect(m, start=1):
    return tuple(float(m.group(start + i)) for i in range(4))


def section(text, start, end):
    a = text.find(start)
    b = text.find(end, a + 1) if a >= 0 else -1
    if a < 0 or b < 0:
        raise Failure(f'Layout section not found: {start}')
    return text[a:b]


class Layout:
    """Button centres derived from the menu source."""

    def __init__(self, menu_file=RUNTIME / 'CareerMenu.cs', explore_file=RUNTIME / 'Explore.cs',
                 width=WIDTH, height=HEIGHT, insets=(0, 0, 0, 0)):
        menu = Path(menu_file).read_text(encoding='utf-8')
        explore = Path(explore_file).read_text(encoding='utf-8')
        self.width, self.height, self.insets = width, height, insets
        self.card = rect(find(rf'card\s*=\s*RideHud\.Box\("Panel",\s*sheet,\s*{RECT}\)', menu, 'card'))
        self.quit = rect(find(rf'home\s*=\s*Line\(rail,\s*"Quit",\s*{RECT}', menu, 'quit'))
        c = find(rf'void Cell\(.*?=>\s*Button\(label,\s*{NUM}\s*\+\s*{NUM}\s*\*\s*\(slot\s*%\s*2\),\s*'
                 rf'{NUM}\s*-\s*{NUM}\s*\*\s*\(slot\s*/\s*2\),\s*{NUM},\s*{NUM}', menu.replace('\n', ' '), 'Cell')
        self.cell = tuple(float(c.group(i)) for i in range(1, 7))

        bay = section(menu, 'case Page.Bay:', 'break;')
        self.lobby = {}
        for m in re.finditer(r'Cell\((\d),\s*LobbyAction\((\d)', bay):
            self.lobby[int(m.group(2))] = self.cell_rect(int(m.group(1)))
        for m in re.finditer(rf'Button\(LobbyAction\((\d),\s*profile\.english\),\s*{RECT}', bay):
            self.lobby[int(m.group(1))] = rect(m, 2)
        if sorted(self.lobby) != list(range(8)):
            raise Failure(f'Expected 8 lobby buttons, found {sorted(self.lobby)}')

        home = r'Button\(L\("Koy","Home"\),\s*' + RECT
        self.career_home = rect(find(home, section(menu, 'case Page.Career:', 'break;'), 'career home'))
        self.settings_home = rect(find(home, section(menu, 'case Page.Settings:', 'break;'), 'settings home'))
        self.quests_home = rect(find(home, section(menu, 'case Page.Quests:', 'break;'), 'quests home'))
        self.shop_close = rect(find(r'Button\("×",\s*' + RECT, menu, 'shop close'))
        result = section(menu, 'case Page.Result:', 'break;')
        self.result_home = self.cell_rect(int(find(r'Cell\((\d),\s*L\("Koy","Home"\)', result, 'result home').group(1)))
        ex = section(explore, 'void ExploreMenu()', 'void WildlifeMenu()')
        self.explore_start = self.cell_rect(int(find(r'Cell\((\d),\s*L\("Başla","Start"\)', ex, 'explore start').group(1)))

    def cell_rect(self, slot):
        x, dx, y, dy, w, h = self.cell
        return (x + dx * (slot % 2), y - dy * (slot // 2), w, h)

    def screen(self, r):
        left, top, right, bottom = self.insets
        w, h = self.width - left - right, self.height - top - bottom
        cx, cy = r[0] + r[2] / 2, r[1] + r[3] / 2
        return round(left + cx * w), round(top + (1 - cy) * h)

    def on_card(self, r):
        x, y, w, h = self.card
        return self.screen((x + r[0] * w, y + r[1] * h, r[2] * w, r[3] * h))

    def points(self):
        names = ['career', 'endless', 'sprint', 'practice', 'explore', 'shop', 'quests', 'settings']
        p = {n: self.on_card(self.lobby[i]) for i, n in enumerate(names)}
        p.update(career_home=self.on_card(self.career_home), settings_home=self.on_card(self.settings_home),
                 quests_home=self.on_card(self.quests_home), shop_close=self.on_card(self.shop_close),
                 explore_start=self.on_card(self.explore_start), quit=self.screen(self.quit))
        return p


def find_adb(given):
    if given:
        return given
    found = shutil.which('adb')
    if found:
        return found
    exe = 'adb.exe' if os.name == 'nt' else 'adb'
    roots = [os.environ.get('ANDROID_HOME'), os.environ.get('ANDROID_SDK_ROOT')]
    if os.environ.get('LOCALAPPDATA'):
        roots.append(os.path.join(os.environ['LOCALAPPDATA'], 'Android', 'Sdk'))
    for r in roots:
        if r and (Path(r) / 'platform-tools' / exe).exists():
            return str(Path(r) / 'platform-tools' / exe)
    raise Failure('adb not found; pass --adb')


class Adb:
    def __init__(self, exe, serial=None):
        self.exe, self.serial, self.log = exe, serial, []

    def run(self, *args, check=True, binary=False, timeout=120, device=True):
        cmd = [self.exe] + (['-s', self.serial] if device and self.serial else []) + [str(a) for a in args]
        self.log.append(' '.join(['adb'] + cmd[1:]))
        r = subprocess.run(cmd, capture_output=True, timeout=timeout)
        # Windows adb emits CRLF already. Avoid a second CR when Path.write_text writes the report.
        out = r.stdout if binary else r.stdout.decode('utf-8', 'replace').replace('\r\n', '\n')
        if check and r.returncode != 0:
            raise Failure(f'{self.log[-1]} failed: {r.stderr.decode("utf-8", "replace").strip() or out}')
        return out if r.returncode == 0 else (b'' if binary else '')


class DryAdb(Adb):
    def __init__(self, serial=None):
        super().__init__('adb', serial or 'emulator-5554')

    def run(self, *args, check=True, binary=False, timeout=120, device=True):
        self.log.append(' '.join(['adb'] + (['-s', self.serial] if device else []) + [str(a) for a in args]))
        a = [str(x) for x in args]
        if a == ['devices']:
            return f'List of devices attached\n{self.serial}\tdevice\n'
        if a[:3] == ['shell', 'wm', 'size']:
            return f'Physical size: {HEIGHT}x{WIDTH}\n'
        if 'resolve-activity' in a:
            return f'{PACKAGE}/com.unity3d.player.UnityPlayerActivity\n'
        if a[:2] == ['shell', 'pidof']:
            return '4242\n'
        if a[:1] == ['install']:
            return 'Success\n'
        if a[:1] == ['logcat'] and '-d' in a:
            return '12-28 12:00:00.000  4242  4260 I Unity   : dry run\n'
        if a[:2] == ['shell', 'cat']:
            return 'Paradise Bay / dry-run\n2400x1080\n'
        if a[:2] == ['exec-out', 'screencap']:
            return b'\x89PNG\r\n\x1a\n' + struct.pack('>I', 13) + b'IHDR' + struct.pack('>II', WIDTH, HEIGHT)
        return b'' if binary else ''


def png_size(data):
    if len(data) < 24 or data[:8] != b'\x89PNG\r\n\x1a\n':
        raise Failure('Screenshot is not a PNG')
    return struct.unpack('>II', data[16:24])


def lobby_visible(frame, layout):
    """Check button fills away from text on the emulator's raw RGBA screencap."""
    w, h = layout.width, layout.height
    if len(frame) < 12 or struct.unpack_from('<II', frame) != (w, h):
        return False
    header = len(frame) - w * h * 4
    if header not in (12, 16) or struct.unpack_from('<I', frame, 8)[0] not in (1, 2):
        raise Failure('Expected an RGBA or RGBX emulator screenshot')
    for slot in (0, 1, 2, 5):
        x, y, width, height = layout.lobby[slot]
        px, py = layout.on_card((x + .15 * width, y + .25 * height, 0, 0))
        rgb = struct.unpack_from('BBB', frame, header + (py * w + px) * 4)
        expected = (235, 73, 30) if slot == 0 else (10, 79, 99)
        if any(abs(a - b) > 18 for a, b in zip(rgb, expected)):
            return False
    return True


def scan_logcat(text, pid=None):
    crashes, errors = [], []
    lines = text.splitlines()
    for i, line in enumerate(lines):
        if any(p.search(line) for p in CRASH_PATTERNS):
            window = '\n'.join(lines[i:i + 4])
            if PACKAGE[-15:] in window or (pid and re.search(rf'\b{pid}\b', line)):
                crashes.append(line.strip())
            continue
        parts = line.split()
        if pid and len(parts) > 4 and parts[2] == str(pid) and parts[4] in ('E', 'F') and ERROR_PATTERN.search(line):
            errors.append(line.strip())
    return crashes, errors


class Tour:
    def __init__(self, adb, layout, out, dry=False, ride=6.0, settle=1.5, launch_wait=12.0):
        self.adb, self.layout, self.out, self.dry = adb, layout, Path(out), dry
        self.p = layout.points()
        self.ride, self.settle, self.launch_wait = ride, settle, launch_wait
        self.steps, self.pid = [], None

    def pause(self, s):
        if not self.dry:
            time.sleep(s)

    def tap(self, name):
        x, y = self.p[name]
        self.adb.run('shell', 'input', 'tap', x, y)
        self.pause(self.settle)

    def swipe(self, x0, y0, x1, y1, ms=400):
        w, h = self.layout.width, self.layout.height
        self.adb.run('shell', 'input', 'swipe', round(x0 * w), round(y0 * h), round(x1 * w), round(y1 * h), ms)

    def alive(self):
        pid = self.adb.run('shell', 'pidof', PACKAGE, check=False).strip()
        if not pid or (self.pid and pid != self.pid):
            raise Failure(f'{PACKAGE} is not running or restarted (was {self.pid}, now {pid or "none"})')
        return pid

    def shot(self, name):
        data = self.adb.run('exec-out', 'screencap', '-p', binary=True)
        size = png_size(data)
        if size != (self.layout.width, self.layout.height):
            raise Failure(f'Screenshot is {size[0]}x{size[1]}, expected {self.layout.width}x{self.layout.height}')
        file = f'{len(self.steps) + 1:02d}-{name}.png'
        if not self.dry:
            (self.out / file).write_bytes(data)
        self.alive()
        self.steps.append({'step': name, 'screenshot': file})

    def connect(self, allow_device=False):
        # Unity can restart the adb server as the build exits. Give the requested emulator time to reconnect.
        deadline = time.monotonic() + 15
        while True:
            listing = self.adb.run('devices', device=False)
            ready = [parts[0] for line in listing.splitlines() if len(parts := line.split()) == 2 and parts[1] == 'device']
            found = self.adb.serial in ready if self.adb.serial else any(d.startswith('emulator-') for d in ready)
            if found or self.dry or time.monotonic() >= deadline:
                break
            self.pause(1)
        if self.adb.serial:
            if self.adb.serial not in ready:
                raise Failure(f'Device {self.adb.serial} is not ready')
        else:
            emulators = [d for d in ready if d.startswith('emulator-')]
            if len(emulators) != 1:
                raise Failure(f'Expected one emulator, found {emulators or "none"}; pass --serial')
            self.adb.serial = emulators[0]
        if not allow_device and not self.adb.serial.startswith('emulator-'):
            raise Failure(f'{self.adb.serial} is not an emulator; pass --allow-device to use it')
        m = re.findall(r'(\d+)x(\d+)', self.adb.run('shell', 'wm', 'size'))
        if not m or sorted(map(int, m[-1])) != sorted((self.layout.width, self.layout.height)):
            raise Failure(f'Display size {m[-1] if m else "unknown"} does not match {self.layout.width}x{self.layout.height}')

    def install(self, apk):
        out = self.adb.run('install', '-r', apk, timeout=600)
        if 'Success' not in out:
            raise Failure(f'Install failed: {out.strip()}')

    def launch(self):
        self.adb.run('shell', 'am', 'force-stop', PACKAGE)
        self.adb.run('logcat', '-c')
        resolved = self.adb.run('shell', 'cmd', 'package', 'resolve-activity', '--brief', PACKAGE).strip().splitlines()
        activity = resolved[-1].strip() if resolved else ''
        if not activity.startswith(PACKAGE + '/'):
            raise Failure(f'No launcher activity for {PACKAGE}')
        self.adb.run('shell', 'am', 'start', '-W', '-n', activity)
        self.pause(self.launch_wait)
        self.pid = self.alive()
        self.wait_lobby(True, 35)

    def wait_lobby(self, expected, timeout=6):
        if self.dry:
            return
        deadline = time.monotonic() + timeout
        while True:
            self.alive()
            frame = self.adb.run('exec-out', 'screencap', binary=True)
            if lobby_visible(frame, self.layout) == expected:
                return
            if time.monotonic() >= deadline:
                self.shot('unexpected-screen')
                raise Failure('Main menu did not appear' if expected else 'Tap did not leave main menu')
            self.pause(.5)

    def page(self, name, back):
        self.tap(name)
        self.wait_lobby(False)
        self.shot(name)
        self.tap(back)
        self.wait_lobby(True)

    def play(self, name):
        previous = self.last_run() if not self.dry else ''
        self.tap(name)
        if name == 'explore':
            self.shot('explore-menu')
            self.tap('explore_start')
        # Steering on the left half, boost on the right half, clear of the quit button.
        self.swipe(.25, .55, .30, .55, 600)
        self.swipe(.75, .75, .75, .74, 500)
        self.pause(self.ride)
        self.shot(name)
        self.tap('quit')
        if not self.dry:
            self.wait_lobby(True)
            report = self.last_run()
            if not report or report == previous:
                raise Failure(f'{name}: bay-last-run.txt was not refreshed')
            (self.out / f'{name}-run.txt').write_text(report, encoding='utf-8')
            course = re.search(r'^Course (-?\d+)\s*/', report, re.MULTILINE)
            if not course or int(course[1]) != MODE_COURSES[name]:
                raise Failure(f'{name}: expected Course {MODE_COURSES[name]}, got {course[1] if course else "unknown"}')
            self.steps[-1]['course'] = int(course[1])

    def run(self):
        self.shot('main-menu')
        self.page('career', 'career_home')
        self.page('quests', 'quests_home')
        self.page('settings', 'settings_home')
        self.page('shop', 'shop_close')
        for mode in MODE_COURSES:
            self.play(mode)
        self.shot('main-menu-end')

    def last_run(self):
        for cmd in (('shell', 'cat', LAST_RUN), ('shell', 'run-as', PACKAGE, 'cat', 'files/bay-last-run.txt')):
            text = self.adb.run(*cmd, check=False)
            if text.strip() and not text.lstrip().startswith(('cat:', 'run-as:')):
                return text
        return ''


def write_report(out, report):
    (out / 'report.json').write_text(json.dumps(report, ensure_ascii=False, indent=2), encoding='utf-8')
    lines = [f'# Ocean Rush emülatör regresyonu', '',
             f'- Durum: {report["status"]}',
             f'- Kuru çalıştırma: {"evet" if report["dry_run"] else "hayır"}',
             f'- APK: {report["apk"]}',
             f'- Cihaz: {report.get("device") or "-"}',
             f'- Başlangıç: {report["started"]}',
             f'- Adım sayısı: {len(report["steps"])}',
             f'- Çökme: {len(report["crashes"])}',
             f'- Hata satırı: {len(report["errors"])}',
             f'- bay-last-run.txt: {"alındı" if report["last_run"] else "alınamadı"}']
    if report.get('failure'):
        lines += ['', f'Hata: {report["failure"]}']
    lines += ['', '## Adımlar', ''] + [f'- {s["step"]}: {s["screenshot"]}' for s in report['steps']]
    if report['crashes'] or report['errors']:
        lines += ['', '## Logcat', '', '```'] + report['crashes'] + report['errors'][:30] + ['```']
    if report['last_run']:
        lines += ['', '## bay-last-run.txt', '', '```', report['last_run'].strip(), '```']
    lines += ['', '## Düğme konumları', ''] + [f'- {k}: {v[0]}, {v[1]}' for k, v in report['buttons'].items()]
    (out / 'report.md').write_text('\n'.join(lines) + '\n', encoding='utf-8')


def main(argv=None):
    ap = argparse.ArgumentParser(description='Ocean Rush Android emulator regression tour')
    ap.add_argument('apk', nargs='?', help='APK to install')
    ap.add_argument('--dry-run', action='store_true', help='plan the tour without calling adb')
    ap.add_argument('--adb', help='path to adb')
    ap.add_argument('--serial', help='emulator serial, e.g. emulator-5554')
    ap.add_argument('--allow-device', action='store_true', help='allow a non-emulator serial')
    ap.add_argument('--out', help='output directory')
    ap.add_argument('--lock-wait', type=float, default=0, help='seconds to wait for the emulator lock')
    ap.add_argument('--ride', type=float, default=6, help='seconds spent in each mode (max 40)')
    ap.add_argument('--launch-wait', type=float, default=12, help='seconds to wait for the main menu')
    ap.add_argument('--insets', default='0,0,0,0', help='safe-area insets left,top,right,bottom in pixels')
    ap.add_argument('--strict', action='store_true', help='fail on logged exceptions too')
    a = ap.parse_args(argv)

    if not a.dry_run and (not a.apk or not Path(a.apk).is_file()):
        ap.error('an existing APK path is required unless --dry-run is used')
    if not 1.5 <= a.ride <= 40:
        ap.error('--ride must be between 1.5 and 40 seconds')
    try:
        insets = tuple(int(v) for v in a.insets.split(','))
        assert len(insets) == 4 and min(insets) >= 0
    except (ValueError, AssertionError):
        ap.error('--insets needs four non-negative integers')

    stamp = datetime.datetime.now().strftime('%Y%m%d-%H%M%S')
    out = Path(a.out) if a.out else ROOT / 'Logs/emu/regression' / (stamp + ('-dry' if a.dry_run else ''))
    out.mkdir(parents=True, exist_ok=True)

    report = {'status': 'failed', 'dry_run': a.dry_run, 'apk': a.apk or '<apk>', 'package': PACKAGE,
              'started': datetime.datetime.now().isoformat(timespec='seconds'), 'lock': str(lock_path()),
              'buttons': {}, 'steps': [], 'crashes': [], 'errors': [], 'last_run': ''}
    # A dry run exercises the same lock on a private file and leaves the shared one alone.
    lock = EmulatorLock(out / LOCK_NAME if a.dry_run else lock_path(), a.lock_wait)
    adb = tour = None
    try:
        layout = Layout(insets=insets)
        report['buttons'] = layout.points()
        with lock:
            adb = DryAdb(a.serial) if a.dry_run else Adb(find_adb(a.adb), a.serial)
            tour = Tour(adb, layout, out, a.dry_run, a.ride, launch_wait=a.launch_wait)
            before = ''
            try:
                tour.connect(a.allow_device)
                report['device'] = adb.serial
                tour.install(report['apk'])
                before = '' if a.dry_run else tour.last_run()
                tour.launch()
                tour.run()
            finally:
                report['steps'] = tour.steps
                if any(' am start ' in c for c in adb.log):
                    logcat = adb.run('logcat', '-d', '-v', 'threadtime', '-b', 'main', '-b', 'system', '-b', 'crash', check=False)
                    (out / 'logcat.txt').write_text(logcat, encoding='utf-8')
                    report['crashes'], report['errors'] = scan_logcat(logcat, tour.pid)
                    report['last_run'] = tour.last_run()
                    report['last_run_fresh'] = bool(report['last_run']) and report['last_run'] != before
                    if report['last_run']:
                        (out / 'bay-last-run.txt').write_text(report['last_run'], encoding='utf-8')
        if report['crashes']:
            report['failure'] = 'Crash found in logcat'
        elif a.strict and report['errors']:
            report['failure'] = 'Exceptions found in logcat'
        elif not report['last_run']:
            report['failure'] = 'bay-last-run.txt could not be collected'
        elif not report['last_run_fresh']:
            report['failure'] = 'bay-last-run.txt was not refreshed by this tour'
        else:
            report['status'] = 'dry-run' if a.dry_run else 'passed'
    except (Failure, subprocess.TimeoutExpired, OSError) as e:
        report['failure'] = str(e)
    if adb:
        (out / 'commands.txt').write_text('\n'.join(adb.log) + '\n', encoding='utf-8')
    write_report(out, report)
    print(f'{report["status"]}: {out / "report.md"}')
    if report.get('failure'):
        print(report['failure'], file=sys.stderr)
    return 0 if report['status'] in ('passed', 'dry-run') else 1


if __name__ == '__main__':
    sys.exit(main())
