"""Offline checks: python Tools/test_quality_tools.py"""
import json
import subprocess
import sys
import tempfile
import unittest
from pathlib import Path

sys.dont_write_bytecode = True
sys.path.insert(0, str(Path(__file__).resolve().parent))
import lifecycle_check as lc
import perf_session as ps

ROOT = Path(__file__).resolve().parents[1]


class QualityToolTests(unittest.TestCase):
    def test_perf_parser_and_dry_run(self):
        left, right = ps.parse(ps.SAMPLE_30), ps.parse(ps.SAMPLE_60)
        self.assertEqual((left['target_n'], right['target_n']), (30, 60))
        self.assertGreater(right['fps_n'], left['fps_n'])
        with tempfile.TemporaryDirectory() as d:
            out = Path(d) / 'summary.json'
            self.assertEqual(ps.main(['--dry-run', '--out', str(out)]), 0)
            data = json.loads(out.read_text(encoding='utf-8'))
            self.assertFalse(data['s22_measured'])
            self.assertTrue(data['complete_30min'])

    def test_lifecycle_dry_run_avoids_wipe(self):
        with tempfile.TemporaryDirectory() as d:
            code = lc.main(['--dry-run', '--out', d])
            self.assertEqual(code, 0)
            report = json.loads((Path(d) / 'report.json').read_text(encoding='utf-8'))
            self.assertEqual(report['status'], 'dry-run')
            names = [s['step'] for s in report['steps']]
            for name in ('cold-start', 'screen-lock', 'process-death', 'save-upgrade'):
                self.assertIn(name, names)
            commands = []
            # Recreate the adb log from a fresh dry run object.
            adb = lc.LifecycleAdb()
            lc.steps(adb, None, True, 0)
            commands = adb.log
            joined = '\n'.join(commands)
            self.assertNotRegex(joined, r'uninstall|pm clear')
            self.assertIn('keyevent', joined)
            self.assertIn('am kill', joined)
            self.assertFalse((Path(d) / lc.er.LOCK_NAME).exists() or False)

    def test_scripts_run_from_repo_root(self):
        for name in ('perf_session.py', 'lifecycle_check.py'):
            r = subprocess.run([sys.executable, str(ROOT / 'Tools' / name), '--dry-run'],
                               cwd=ROOT, capture_output=True, text=True, encoding='utf-8')
            self.assertEqual(r.returncode, 0, r.stderr)


if __name__ == '__main__':
    unittest.main()
