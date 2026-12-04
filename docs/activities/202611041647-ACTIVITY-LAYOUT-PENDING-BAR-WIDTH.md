# Intrinsic width of the change bar

The user's capture showed the broken summary despite the space available at the viewport. The page already uses the global SUIPendingChangesBar component. The 48rem limit was replaced by an intrinsic width limited to viewport. The responsive layout of the actions below 600px remains.

References: user capture and existing component; no change of tokens, colors or actions.

Validation: Consumer browser test played two lines on 1849px before the change and passed later, including 1440/768/390px, save and discard. Fixture build passed (existing notices); Four tests hangingchangesbartests passed. Library commit: 7c223ef; consumer regression: bd3d59ae. Consumer published by deploy.py in eveo-apps, point-apps and castrum-apps: version 1.26.1104.1947+bd3d59ae083d26423a72c12b9bd780f5d3e372c9. All Healthy; hashes of DLL, WASM and CSS shared checked against the artifact. Healthy public endpoint. Functional flows tested in the fixture alone, without editing actual data.
