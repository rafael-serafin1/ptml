# HEADER 1
## HEADER 2
...

## PTML `font` output

The Markdown scope emits inline HTML styles so multiple `font` values can be
combined:

```html
<span style="font-style: italic">italic</span>
<span style="font-weight: bold">bold</span>
<span style="font-weight: bold; font-style: italic">italic and bold</span>
<span style="text-decoration: line-through">strike-through</span>
<span style="filter: invert(1)">reverse</span>
<span style="opacity: 0.5">dim</span>
<span style="text-decoration: underline">underline</span>
<span style="text-decoration: overline">overline</span>
<span style="text-decoration: underline double">double-underline</span>
<span style="visibility: hidden">conceal</span>
```

`slow-blink` and `rapid-blink` are emitted without a Markdown style; Markdown
does not preserve terminal blink animation.