# Headers and dialogues on the tablet

SUIPageHeader reserves a legible basis for identity and allows large actions to occupy another line. Up to 760px, identity occupies the entire line; do not fix height of identity when changing direction of flex.

SUIDialogHost uses max-height90dvh and internal scrolling. In the consumer HTML document Android/Chrome, declare:

```html
<meta name="viewport" content="width=device-width, initial-scale=1.0, interactive-widget=resizes-content">
```

This makes the keyboard also reduce the layout viewport, instead of covering the footer. In portrait the dialogue can fit in whole; in landscape, use the internal scrolling to achieve actions. Do not use fixed viewport or impose limit with physical screen height. Support for the directive depends on the browser; validate on the consumer device.
