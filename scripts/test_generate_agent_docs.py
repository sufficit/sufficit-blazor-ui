import json
import tempfile
import unittest
from pathlib import Path

from generate_agent_docs import DEFAULT_CATALOG, build_full, build_index, load, write


class AgentDocsTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        cls.components = load(DEFAULT_CATALOG)

    def test_index_lists_every_catalogued_component(self):
        index = build_index(self.components, 'https://example.test/sui/')
        for component in self.components:
            self.assertIn(f"`{component['name']}`", index)
        self.assertIn('https://example.test/sui/llms-full.txt', index)

    def test_full_reference_carries_every_example_and_live_parameter(self):
        full = build_full(self.components)
        for component in self.components:
            self.assertIn(f"### {component['name']}", full)
            self.assertIn(component['source'].rstrip(), full)
            for parameter in component['parameters']:
                if not parameter['deprecated']:
                    self.assertIn(f"| `{parameter['name']}` |", full)

    def test_obsolete_parameters_are_not_offered_as_usable(self):
        full = build_full(self.components)
        self.assertNotIn('| `UserAttributes` |', full)

    def test_setup_names_the_three_hosts(self):
        index = build_index(self.components, 'https://example.test/')
        for host in ('SUIDialogHost', 'SUISnackbarHost', 'SUIToastHost', 'AddSufficitUI'):
            self.assertIn(host, index)

    def test_written_manifest_round_trips(self):
        with tempfile.TemporaryDirectory() as directory:
            write(directory, self.components, 'https://example.test/')
            manifest = json.loads((Path(directory) / 'components.json').read_text(encoding='utf-8'))
            self.assertEqual(len(self.components), len(manifest))
            self.assertTrue((Path(directory) / 'llms.txt').stat().st_size > 0)
            self.assertTrue((Path(directory) / 'llms-full.txt').stat().st_size > 0)


if __name__ == '__main__':
    unittest.main()
