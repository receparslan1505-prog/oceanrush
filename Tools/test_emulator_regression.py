"""Offline checks for emulator_regression.py: python Tools/test_emulator_regression.py"""
import json
import sys
import tempfile
import unittest
from unittest.mock import patch
from pathlib import Path

sys.dont_write_bytecode = True
sys.path.insert(0, str(Path(__file__).resolve().parent))
import emulator_regression as er


class EmulatorRegressionTests(unittest.TestCase):
    def test_reconnect_after_build(self):
        adb = er.DryAdb()
        tour = er.Tour(adb, er.Layout(), '.')
        with patch.object(tour, 'pause') as pause, patch.object(adb, 'run', side_effect=[
            'List of devices attached\n', 'emulator-5554 offline\n', 'emulator-5554 device\n', 'Physical size: 1080x2400\n'
        ]):
            tour.connect()
            self.assertEqual(pause.call_count, 2)

    @patch('emulator_regression.subprocess.run')
    def test_windows_adb_normalizes_only_text(self, run):
        run.return_value.returncode = 0
        run.return_value.stdout = b'one\r\ntwo\n'
        adb = er.Adb('adb')
        self.assertEqual(adb.run('logcat'), 'one\ntwo\n')
        self.assertEqual(adb.run('exec-out', 'screencap', binary=True), b'one\r\ntwo\n')

    def test_buttons_come_from_career_menu(self):
        p = er.Layout().points()
        # Career cell: card (.40,.035,.575,.93), cell (.045,.462,.446,.152)
        self.assertEqual(p['career'], (round((.40 + .268 * .575) * 2400), round((1 - (.035 + .538 * .93)) * 1080)))
        self.assertEqual(p['quit'], (round(.0695 * 2400), round((1 - .091) * 1080)))
        self.assertEqual(len(set(p[k] for k in ('career', 'endless', 'sprint', 'practice', 'explore', 'shop', 'quests', 'settings'))), 8)
        for x, y in p.values():
            self.assertTrue(0 <= x < 2400 and 0 <= y < 1080)

    def test_insets_shift_points(self):
        a, b = er.Layout().points(), er.Layout(insets=(90, 0, 0, 0)).points()
        self.assertGreater(b['quit'][0], a['quit'][0])

    def test_lock_is_exclusive_and_released(self):
        with tempfile.TemporaryDirectory() as d:
            path = Path(d) / er.LOCK_NAME
            with er.EmulatorLock(path):
                self.assertTrue(path.exists())
                with self.assertRaises(er.Failure):
                    with er.EmulatorLock(path):
                        pass
                self.assertTrue(path.exists())
            self.assertFalse(path.exists())

    def test_logcat_scan(self):
        log = '\n'.join([
            '12-28 12:00:00.000  4242  4242 E AndroidRuntime: FATAL EXCEPTION: main',
            f'12-28 12:00:00.000  4242  4242 E AndroidRuntime: Process: {er.PACKAGE}, PID: 4242',
            '12-28 12:00:01.000  4242  4260 E Unity   : NullReferenceException: Object reference',
            '12-28 12:00:02.000   999   999 E Other   : IllegalStateException: nope',
        ])
        crashes, errors = er.scan_logcat(log, '4242')
        self.assertEqual((len(crashes), len(errors)), (1, 1))
        native = f'12-28 12:00:00.000  77  78 F libc    : Fatal signal 11 (SIGSEGV), code 1, fault addr 0x0 in tid 78 (UnityMain), pid 77 ({er.PACKAGE[-15:]})'
        self.assertEqual(len(er.scan_logcat(native)[0]), 1)
        other = '12-28 12:00:00.000  77  78 E AndroidRuntime: FATAL EXCEPTION: main\n12-28 12:00:00.000  77  78 E AndroidRuntime: Process: com.other, PID: 77'
        self.assertEqual(er.scan_logcat(other, '4242')[0], [])

    def test_dry_run_uses_only_tap_and_swipe(self):
        with tempfile.TemporaryDirectory() as d:
            self.assertEqual(er.main(['--dry-run', '--out', d]), 0)
            report = json.loads((Path(d) / 'report.json').read_text(encoding='utf-8'))
            self.assertEqual(report['status'], 'dry-run')
            steps = [s['step'] for s in report['steps']]
            for name in ('main-menu', 'career', 'endless', 'sprint', 'practice', 'explore'):
                self.assertIn(name, steps)
            commands = (Path(d) / 'commands.txt').read_text(encoding='utf-8').splitlines()
            for c in commands:
                self.assertNotRegex(c, r'uninstall|pm clear|\brm\b|keyevent|monkey')
                if ' input ' in c:
                    self.assertRegex(c, r'shell input (tap|swipe) ')
            self.assertTrue(any('install -r' in c for c in commands))
            self.assertTrue((Path(d) / 'bay-last-run.txt').exists())
            self.assertFalse((Path(d) / er.LOCK_NAME).exists())

    def test_missed_mode_or_stale_report_fails(self):
        with tempfile.TemporaryDirectory() as d:
            tour = er.Tour(er.DryAdb(), er.Layout(), d, ride=0, settle=0)
            tour.wait_lobby = lambda expected: None
            for before, after in [('Course -2 / old', 'Course -2 / old'), ('old', 'Course -1 / fresh')]:
                reports = iter([before, after])
                tour.last_run = lambda: next(reports)
                with self.assertRaises(er.Failure):
                    tour.play('sprint')
            reports = iter(['old', 'Paradise Bay\nCourse -2 / seed 18'])
            tour.last_run = lambda: next(reports)
            tour.play('sprint')
            self.assertEqual(tour.steps[-1]['course'], -2)

    def test_lobby_wait_distinguishes_boot_and_menu(self):
        layout = er.Layout(width=240, height=108)
        frame = bytearray(er.struct.pack('<IIII', 240, 108, 1, 0)) + bytearray(240 * 108 * 4)
        self.assertFalse(er.lobby_visible(frame, layout))
        for slot in (0, 1, 2, 5):
            x, y, w, h = layout.lobby[slot]
            px, py = layout.on_card((x + .15 * w, y + .25 * h, 0, 0))
            color = (235, 73, 28) if slot == 0 else (13, 79, 99)
            er.struct.pack_into('BBB', frame, 16 + (py * 240 + px) * 4, *color)
        self.assertTrue(er.lobby_visible(frame, layout))


if __name__ == '__main__':
    unittest.main()
