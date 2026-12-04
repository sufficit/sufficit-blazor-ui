# SUISelect Icons

Request: Restore mailbox icons using public library API.

- SUISelect.StartIcon and IconColorValue: fixed adornment; SUISelectItem.Icon and IconColorValue: option icon in menu and selection. Uses SUIIcon, color tokens and aria-hidden; does not change accessible valores/nome. Absence of icon does not reserve space.
- Snapshot of the option includes icon/color for dynamic update. Styles keep text aligned to the beginning, uncompressed icon and a single scroll. No CSS on feature.
- Catalogue, example, documentation and updated public baseline (four new parameters, none removed).
- Restored original greeting icons (success), farewell (warning), default (info) and silence in consumer sufficit-blazor.
- 1135 library tests passed, including two new icon tests/dynamic update; first execution required to complete catalog and baseline. Build consumer and fixture: zero errors, already present dependency and source warnings.
- npm run build:css and check:css passed; 61556 B raw / 11229 gzip / 9791 brotli, within budget.
- Fixture Playwright: 1440/768/390, icons, selection null/Guid.Empty/Guid, enum, Home/Enter/Escape, menu inside the viewport, a scrollable area without pageerror. Mobile capture inspected; corrected alignment after first inspection. Evidence /tmp/voicemail-select-evidence.
- Limit: fixture with local status; does not validate backend/persistência or full page authenticated. No commit, no release, no deploy. Deploy of the consumer remains pending decision already requested by other changes in the checkout.
