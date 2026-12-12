"""Builds a Partner Center listing import from a fresh export.

Usage: python store/tools/ms_listing_import.py <exported listingData.csv> <output.csv> [--refresh-assets]

By default only text fields and the existing override flag are imported.
With --refresh-assets, upload the current screenshots to the en-us listing first and export again: every
language reuses the en-us DesktopScreenshot1-6 URLs with its own captions. Text comes
from store/listing-text via build_listings.py; logos and other assets in the export are
kept, and languages missing from the export are added as new columns.
"""
import csv
import io
import re
import sys
from pathlib import Path

sys.path.insert(0, str(Path(__file__).resolve().parent.parent))
import build_listings as bl  # noqa: E402

LISTING_LANGUAGES = {
    "default": "en-US", "en-us": "en-US", "en": "en-US", "ar": "ar", "ar-ae": "ar", "cs-cz": "cs-CZ",
    "da-dk": "da-DK", "de-de": "de-DE", "es": "es", "es-es": "es", "fi-fi": "fi-FI", "fr": "fr", "fr-fr": "fr",
    "hi": "hi", "hi-in": "hi", "hu-hu": "hu-HU", "id": "id", "it-it": "it-IT", "ja-jp": "ja-JP", "ko-kr": "ko-KR",
    "nb-no": "nb-NO", "nl-nl": "nl-NL", "pl-pl": "pl-PL", "pt-br": "pt-BR", "ro": "ro", "ru": "ru", "ru-ru": "ru",
    "th": "th", "tr": "tr", "tr-tr": "tr", "vi": "vi", "zh-cn": "zh-CN",
}
SCREENSHOTS = 6


def search_terms(t):
    terms = [term.strip() for term in t["search_terms"]]
    normalized = {" ".join(term.casefold().split()) for term in terms}
    if (not 1 <= len(terms) <= 7 or len(normalized) != len(terms) or "" in normalized
            or any(len(term) > 40 for term in terms)
            or sum(len(term.split()) for term in terms) > 21
            or any(re.search(r"\b(?:free|best)\b", term) for term in normalized)):
        raise ValueError("Use distinct, descriptive Store keywords within the listing limits.")
    return terms


def main(export_path, output_path, *, refresh_assets=False):
    rows = list(csv.reader(open(export_path, encoding="utf-8-sig")))
    header = rows[0]
    for column in LISTING_LANGUAGES:
        if column not in header:
            header.append(column)
    for row in rows[1:]:
        row.extend([""] * (len(header) - len(row)))
    fields = {row[0]: row for row in rows[1:] if row and row[0]}
    en = header.index("en-us")
    shots = [fields[f"DesktopScreenshot{i}"][en] for i in range(1, SCREENSHOTS + 1)]
    if refresh_assets and not all(shots):
        sys.exit("Upload the screenshots to the en-us listing and export again first.")

    texts = {}
    count = 0
    for column, source in LISTING_LANGUAGES.items():
        if column == "default" and not fields["Title"][header.index(column)]:
            continue
        count += 1
        if source not in texts:
            texts[source] = bl.load(source)
        t = texts[source]
        col = header.index(column)
        values = {
            "Title": bl.MS_TITLE, "SortTitle": bl.MS_TITLE, "Description": bl.ms_description(t),
            "ShortDescription": t["ms_short"], "ReleaseNotes": bl.ms_notes(t),
        }
        values.update({f"Feature{i + 1}": (t["features"][i] if i < len(t["features"]) else "") for i in range(20)})
        terms = search_terms(t)
        values.update({f"SearchTerm{i + 1}": (terms[i] if i < len(terms) else "") for i in range(7)})
        for i in range(SCREENSHOTS if refresh_assets else 0):
            values[f"DesktopScreenshot{i + 1}"] = shots[i]
            values[f"DesktopScreenshotCaption{i + 1}"] = t["captions_windows"][i]
        for field, value in values.items():
            fields[field][col] = value
    # Omitted asset rows leave existing per-language order and captions intact.
    rows = [row for row in rows if row[0] in {"Field", "OverrideLogosForWin10"}
            or row[2] == "Text" and "Screenshot" not in row[0]
            or refresh_assets and row[0].startswith("DesktopScreenshot")]

    buffer = io.StringIO()
    csv.writer(buffer, lineterminator="\r\n").writerows(rows)
    Path(output_path).write_bytes(buffer.getvalue().encode("utf-8-sig"))
    print(f"Wrote {output_path} with {count} language columns.")


if __name__ == "__main__":
    if len(sys.argv) not in (3, 4) or len(sys.argv) == 4 and sys.argv[3] != "--refresh-assets":
        sys.exit(__doc__)
    main(sys.argv[1], sys.argv[2], refresh_assets="--refresh-assets" in sys.argv)
