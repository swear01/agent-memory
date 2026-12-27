---
title: Template-based PowerPoint decks - photo sourcing, template rules, CJK boxes in renders, Codex helper failures
scope: domains/documents
status: active
updated: 2026-12-28
tags: [powerpoint, pptx, presentation, template, visual-qa, speaker-notes]
---

# Template-based PowerPoint editing

## Content and layout

- Start from the supplied template or a deck derived from it. Keep the template's legal/confidential page, footer, colours and masters intact.
- Keep visible text short. Put context, caveats and source notes in speaker notes.
- Use one language for visible descriptions except proper names and template-owned text. Remove leftover placeholder bullets.

## Image selection

- A public business photo can fill a gap after visual inspection. Record its source and disclose visible watermarks.
- Two context thumbnails around 260 × 160 on a 16:9 slide fit below a short three-bullet body and above the footer.
- For a trip deck, keyword search in the photo library missed the good shots. Going through it day by day with labelled contact sheets found them.
- A full-page screenshot of a photo site includes the toolbar and black borders, and fetching the image URL outside the logged-in browser returns a login page. Export the image from the logged-in page.
- If no suitable photo exists, drop the slide or keep the story in the notes.

## Merging two decks built from the same template

- Body bullets of the second deck disappeared after a merge: layouts with the same name can differ. Import the second deck's own layouts, remap its slides to them, and compare enlarged renders with the originals; thumbnails hide missing bullets.

## Verification

- LibreOffice can show CJK text as boxes when the named font is not applied. Switch to an installed CJK font (for example Noto Sans CJK TC) and render again.
- With Codex's bundled presentation helpers, a missing `RUNTIME_NODE_MODULES` or `RUNTIME_NODE` makes the scripts fail before the deck is checked. Set the runtime variables for Node, Node modules, Python and the override binaries first.
