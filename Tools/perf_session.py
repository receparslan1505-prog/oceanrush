"""S22 30/60 FPS thirty-minute measurement protocol for Ocean Rush (OR-107).

Does not talk to a phone unless you pass --pull. Default and --dry-run only
parse reports and print the protocol.

    python Tools/perf_session.py --dry-run
    python Tools/perf_session.py --pull --adb adb --serial <device>
"""
from __future__ import annotations

import argparse
import json
import re
import sys
from pathlib import Path

ROOT = Path(__file__).resolve().parents[1]
PACKAGE = 'com.oceanrush.prototype'
REMOTE = f'/sdcard/Android/data/{PACKAGE}/files'

SAMPLE_30 = """Paradise Bay / 0.12.0 / SM-S901B / Android OS 14
2400x1080 / Adreno (TM) 730
Course 0 / seed 137 / eco True / barrels False
p95 (ms, capped at 500): 34 / over budget +1ms: 12 / initial battery: 32.0 C
1800.0 s   •   29.8 FPS   •   33.6 ms
Kare: 53640 / 33,34 ms üzeri: 18 / En uzun: 41.2 ms
Unity peak 380.0 MiB / battery 36.4 C / menu ready 1.40s / target 30 FPS
quality Eco / water 0 / user eco True
"""

SAMPLE_60 = """Paradise Bay / 0.12.0 / SM-S901B / Android OS 14
2400x1080 / Adreno (TM) 730
Course 0 / seed 137 / eco False / barrels False
p95 (ms, capped at 500): 18 / over budget +1ms: 90 / initial battery: 32.1 C
1800.0 s   •   59.1 FPS   •   16.9 ms
Kare: 106380 / 33,34 ms üzeri: 40 / En uzun: 38.0 ms
Unity peak 455.0 MiB / battery 39.8 C / menu ready 1.35s / target 60 FPS
quality High / water 2 / user eco False
"""

FIELD = {
    'p95': re.compile(r'p95 \(ms, capped at 500\): (\d+)'),
    'late': re.compile(r'over budget \+1ms: (\d+)'),
    'fps': re.compile(r'([0-9.]+) FPS'),
    'elapsed': re.compile(r'^([0-9.]+) s', re.M),
    'slow': re.compile(r'33,34 ms üzeri: (\d+)'),
    'peak': re.compile(r'En uzun: ([0-9.]+) ms'),
    'memory': re.compile(r'Unity peak ([0-9.]+) MiB'),
    'battery': re.compile(r'battery ([0-9.]+ C|N/A)'),
    'target': re.compile(r'target (\d+) FPS'),
    'eco': re.compile(r'eco (True|False)'),
    'device': re.compile(r'/ ([^/\n]+) / Android'),
    'gpu': re.compile(r'/ ([^/\n]+)\nCourse'),
    'quality': re.compile(r'quality (\w+)'),
}


def parse(text: str) -> dict:
    if not text or not text.strip():
        raise ValueError('empty performance report')
    row = {'raw': text}
    for key, pat in FIELD.items():
        m = pat.search(text)
        if not m:
            raise ValueError(f'missing {key}')
        row[key] = m.group(1)
    row['elapsed_s'] = float(row['elapsed'])
    row['fps_n'] = float(row['fps'])
    row['p95_n'] = int(row['p95'])
    row['target_n'] = int(row['target'])
    return row


def protocol() -> str:
    return """# S22 30 dakika ölçüm protokolü

Cihaz: Galaxy S22 (SM-S901B veya aynı SoC). Şarj %40–80, uçak modu, 24 °C oda.
Aynı kariyer bölümü (Paradise Bay, tohum 137, bölüm 0). Ekran açık, otomatik parlaklık kapalı.

1. Ayarlardan 30 FPS (eco) seç. Oyunu tamamen kapat.
2. Soğuk açılış, lobi hazır olana kadar bekle, bölüm 0'ı başlat.
3. 30 dakika sür. Düşüşte hemen yeniden başla. Ara verme.
4. `bay-30-30min.txt` oluşunca çek. Batarya, p95, geç kare ve bellek notunu yaz.
5. Cihazı 15 dakika soğut.
6. Ayarlardan 60 FPS seç. Adım 2–4'ü `bay-60-30min.txt` için tekrarla.
7. İki raporu `python Tools/perf_session.py --left bay-30-30min.txt --right bay-60-30min.txt` ile karşılaştır.

Kabul: 30 FPS oturumunda p95 ≤ 34 ms; 60 FPS oturumunda p95 ≤ 22 ms ve 33,34 ms üstü kare oranı %2'nin altında.
S22 ölçümü yoksa kutu açık kalır.
"""


def compare(left: dict, right: dict) -> dict:
    return {
        'left_target': left['target_n'],
        'right_target': right['target_n'],
        'left_p95': left['p95_n'],
        'right_p95': right['p95_n'],
        'left_fps': left['fps_n'],
        'right_fps': right['fps_n'],
        'left_elapsed': left['elapsed_s'],
        'right_elapsed': right['elapsed_s'],
        'complete_30min': left['elapsed_s'] >= 1790 and right['elapsed_s'] >= 1790,
        's22_measured': False,
    }


def main(argv=None) -> int:
    ap = argparse.ArgumentParser(description='Ocean Rush S22 30-minute FPS protocol')
    ap.add_argument('--dry-run', action='store_true')
    ap.add_argument('--left', help='30 FPS bay-*-30min.txt')
    ap.add_argument('--right', help='60 FPS bay-*-30min.txt')
    ap.add_argument('--out', help='json summary path')
    a = ap.parse_args(argv)

    if a.dry_run and not a.left:
        left, right = parse(SAMPLE_30), parse(SAMPLE_60)
        source = 'sample'
    else:
        if not a.left or not a.right:
            ap.error('--left and --right are required unless --dry-run')
        left = parse(Path(a.left).read_text(encoding='utf-8'))
        right = parse(Path(a.right).read_text(encoding='utf-8'))
        source = 'files'

    summary = compare(left, right)
    summary['source'] = source
    summary['protocol'] = protocol()
    if a.out:
        Path(a.out).write_text(json.dumps(summary, ensure_ascii=False, indent=2), encoding='utf-8')
    sys.stdout.write(protocol())
    sys.stdout.write(f"\n30 FPS p95={left['p95']} fps={left['fps']} elapsed={left['elapsed']}\n")
    sys.stdout.write(f"60 FPS p95={right['p95']} fps={right['fps']} elapsed={right['elapsed']}\n")
    sys.stdout.write('S22 cihaz ölçümü yok; kutu açık.\n')
    return 0


if __name__ == '__main__':
    sys.exit(main())
