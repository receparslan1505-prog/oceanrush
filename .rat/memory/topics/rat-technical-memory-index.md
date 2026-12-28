# OceanRush RAT teknik hafıza indeksi

status: active

Bu dosya proje reposunda sürümle taşınan teknik hafıza girişidir. Ayrıntılı mimari özetler makineye özel bot home overlay'inde de bulunabilir; aynı `topic_id` her iki yerde varsa repo kopyası önceliklidir (RAT-110-A).

## Taşınır kaynaklar (Git)

- Oyun ve tasarım belgeleri: `Docs/` (Design, AndroidRoadmap, bölüm raporları).
- Görev panosu: `TASKS.md` ve `Docs/AndroidRoadmap.md` içindeki OR kimlikleri.
- Bu dizin: `.rat/memory/topics/` — commit ile paylaşılır; sır ve mutlak makine yolları yazılmaz.

## Taşınmaz / yerel katmanlar

- Orca bot home `.rat/oceanrush_overlay/memory/topics/` — pilot notları; otomatik Git sync yok.
- Bot home `.rat/local_state/` — checkpoint, görev mağazası, ephemeral onay tüketimi.
- `rat/workspace_binding.json` içindeki mutlak `path` isteğe bağlıdır; `RAT_BOUND_PROJECT_ROOT` veya `orca_repo_id` metadata tercih edilir.

## Toolkit bağlantısı

- Workspace binding şeması: `rat-workspace-binding/v1`.
- Salt okunur yükleme: `rat --bot-home <home> --local-state <dir> resume refresh` ve `rat memory audit --scope hybrid`.