import unittest
from metadata import canonical_meta

class MetadataIdentityTests(unittest.TestCase):
    def test_package_identity_wins_without_aliasing_different_assets(self):
        canonical='a'*32;other='b'*32
        for width in (7,8):
            with self.subTest(marker_width=width):
                original='fileFormatVersion: 2\n'+'<'*width+' HEAD\nguid: '+canonical+'\n'+'='*width+'\nguid: '+other+'\n'+'>'*width+' alternate\nNativeFormatImporter:\n  mainObjectFileID: 2100000\n'
                clean,record=canonical_meta(original,canonical)
                self.assertEqual(clean.count('guid:'),1)
                self.assertIn('guid: '+canonical,clean)
                self.assertIn('mainObjectFileID: 2100000',clean)
                self.assertEqual(record['discardedBranchGuids'],[other])
                self.assertIn('<<<<<<<',original)

    def test_importer_conflict_requires_real_review(self):
        original='fileFormatVersion: 2\n<<<<<<< HEAD\nguid: '+'a'*32+'\n  sRGBTexture: 1\n=======\nguid: '+'b'*32+'\n  sRGBTexture: 0\n>>>>>>> alternate\n'
        with self.assertRaises(ValueError):canonical_meta(original,'a'*32)

if __name__=='__main__':unittest.main()
