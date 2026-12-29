---
title: Narrated talk rendered live in the browser instead of an MP4
scope: tools/media
status: active
updated: 2026-12-30
---

For a talk with an AI voice that must stay editable: a canvas page plus one audio file per scene. No video render, and it fits in Git.

## Structure that worked

- The audio is the clock. Every frame is a pure function of (scene, time), so seeking, speed changes and screenshots of any moment all work.
- Put named cues such as `{drop}` in the narration text; the speech script turns them into times, and the drawing code only uses the names. New speech then moves the pictures with it.
- Name each audio file by a hash of its text and voice settings, so only changed scenes are made again. Keep titles out of the hash.
- Build two outputs from one source: the web page, and one HTML file with fonts, images and audio inside for a talk without network.

## Kokoro speech

- It needs `torch==2.8.0`: newer torch fails on `jit.script`. The CPU wheel is enough.
- On a busy many-core machine it is many times slower or times out. Set `OMP_NUM_THREADS=4` to `8`, or copy the environment and `HF_HOME` to an idle machine and set `HF_HUB_OFFLINE=1`.
- Check the words by transcribing with faster-whisper and comparing with the text. Weak first words ("Don't", "And", "Take any") get lost at high speed; start the sentence with a stressed word.

## Checks before publishing

1. Draw every frame at a fixed step and catch errors and `NaN`. Errors at a scene change do not show in sample pictures.
2. Look at pictures taken in the middle of each cross-fade; most overlaps are there, not in the settled frames.
3. Play the whole file once in real time and log audio time minus picture time.
4. Jump to every segment and check that sound starts.
5. Decode a QR code from a 720p screenshot saved at low JPEG quality, as in a video call.
6. After the push, compare the hash of the live page with the build. GitHub Pages takes from seconds to minutes.

In headless Chrome on some servers the audio clock never advances; run the sound tests on another host before looking for a bug in the page.

## Controls viewers expect

A canvas page has no player, so everything a `<video>` gives must be built. (For a new player, try a library such as Video.js 10 first; fitting one to a finished talk is not worth it.) After the talk people open the link on their own and miss it. Build it from the start:

- Play button, click on the picture, a bar to drag with a preview, volume, 10 s jumps, speed, chapters, captions, full screen, replay at the end. The preview is cheap: draw the same frame function on a small canvas.
- `<meta name="viewport">` with `minimum-scale=1` and a phone layout. Without it the start button is a few pixels high.
- One `Audio` element for all scenes, started in the first tap, with a new `src` (Blob URL) per scene. Phones allow sound only to an element that a tap has started. (WebKit's advice; not tested on a real phone.) Stop the clock while it loads or seeks: WebKit takes up to half a second.
- If `play()` is refused or the file is broken, stop and show it, with "Try again" and "Go on without sound". A clock that runs on silently looks like a talk without a voice.
- Change scene on the `ended` event, not in the frame callback: a hidden tab draws no frames.
- `navigator.wakeLock` while playing, or the screen goes dark; a canvas does not count as a video.
- Bar proportional to time, chapter marks on it, times in narration seconds at every speed.
- Keyboard focus must show a hidden bar and stay on a control when a menu redraws; give single-letter keys an off switch.
- Clamp a volume read from `localStorage`: a value outside 0 to 1 throws and stops playback.
- `navigator.mediaSession` handlers, and a `pause` listener on the audio, or the clock runs on after a call or a media key.
- A "Loading" state on the start button: the markup shows before the large scripts are there.
- Lift the captions while the bar is visible.
- In a click handler on the page, test the origin with `composedPath()`, not `target.closest()`: a button that swaps its icon has already removed the clicked node, and the click counts twice.

## Google Meet

Share the browser **tab** with tab audio on. Sharing a window or the screen may send no sound. Tab capture can be tested locally, but only a real call proves the whole chain.
