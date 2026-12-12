import importlib.util
from pathlib import Path
import unittest

STORE = Path(__file__).resolve().parents[1]
spec = importlib.util.spec_from_file_location("listing_import", STORE / "tools/ms_listing_import.py")
listing = importlib.util.module_from_spec(spec)
spec.loader.exec_module(listing)


class StoreMetadataTests(unittest.TestCase):
    def test_search_terms_and_selection_feature_in_every_language(self):
        for lang in set(listing.LISTING_LANGUAGES.values()):
            with self.subTest(lang=lang):
                t = listing.bl.load(lang)
                self.assertEqual(len(listing.search_terms(t)), 7)
                self.assertIn(t["b_selection"], listing.bl.ms_description(t))
                self.assertIn(t["b_selection"], listing.bl.play_description(t))
                self.assertIn(t["b_controls"], listing.bl.ms_description(t))
                self.assertTrue(0 < len(t["notes_ms"]) <= 1500)

    def test_rejected_and_oversize_terms(self):
        for terms in [["Torrent Free"], ["best"], ["a"] * 2, ["abc", "  ABC"],
                      [str(i) for i in range(8)], ["y" * 41], ["one two three four " + str(i) for i in range(6)]]:
            with self.assertRaises(ValueError):
                listing.search_terms({"search_terms": terms})
