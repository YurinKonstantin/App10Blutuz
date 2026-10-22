# Converts tools/loc/<locale>.txt ("Key = value" lines) into tools/i18n_<locale>.json for generate-locales.ps1.
import json, glob, os, sys

here = os.path.dirname(os.path.abspath(__file__))
for f in sorted(glob.glob(os.path.join(here, "loc", "*.txt"))):
    loc = os.path.splitext(os.path.basename(f))[0]
    d = {}
    for n, line in enumerate(open(f, encoding="utf-8"), 1):
        line = line.rstrip("\n")
        if not line.strip() or line.startswith("#"):
            continue
        k, sep, v = line.partition(" = ")
        if not sep:
            sys.exit(f"{f}:{n}: bad line")
        d[k.strip()] = v
    out = os.path.join(here, f"i18n_{loc}.json")
    json.dump({loc: d}, open(out, "w", encoding="utf-8"), ensure_ascii=False, indent=1)
    print(loc, len(d))
