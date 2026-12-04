# SUITabs: startup after browsing

Reported exception: initialize received element null and tried to addEventListener. Asynchronous import allows root removal before startup.

Correction: module ignores null/desconectadas roots, reveal does the same validation, component accompanies discard and releases imported module after removal. Missing booting may try again in next render. Increased module cache for v3. No change of public API.

JavaScript regression played TypeError before correction and passed later: 3 scenarios (root ausente/desconectada, teclado/dispose, reverse horizontal/vertical). Existing Suite: 962 tests passed. Pending import test and discard validize that initialize is never called on the removed root.

## Entrega

Code commit UI 0dcd3de and consumer Blazor f07cdb07 sent directly to main as per current authorization. Installed by official deploy.py on all three servers: eveo-apps, apoint-apps and castrum-apps. All responded Healthy with version 1.26.1014.1842+f07cdb07. Module v3 of the three nodes and the public URL compared byte to byte with the corrected source: identical (SHA-256 db33c4af4dddff01a0da5b786e402760171bfc7db6d64e52ae8b00c7f7c276).

Library IC still checking static site at checkpoint; authenticated validation of the user screen not executed. The circuit already affected needs to be recreated by page recharge.
