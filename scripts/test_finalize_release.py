import unittest

from finalize_release import updated_project


class BaselineTests(unittest.TestCase):
    def test_only_newer_stable_version_advances_baseline(self):
        source = '<PackageValidationBaselineVersion Condition="true">2.26.1202.1800</PackageValidationBaselineVersion>'
        for version in ('2.26.1201.1812', '2.26.1202.1800', '2.26.1202.1812-rc.1'):
            with self.subTest(version=version):
                self.assertEqual(updated_project(source, version), source)
        self.assertEqual(updated_project(source, '2.26.1202.1812'), source.replace('1800', '1812'))
