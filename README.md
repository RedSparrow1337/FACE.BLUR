FaceBlur: Bodycam-style pixelated face censor
FaceBlur covers bots’ faces with a chunky square pixel mosaic, like the “identity hidden” boxes in news footage and bodycam clips. Inspired by the effect from the game Bodycam.

What it does
Draws a flat square mosaic over the head. Not a blur: big, crisp blocks.
The blocks take their colors from the scene (skin, helmet, balaclava, shadows), so the mosaic stays alive as things move.
Follows the head: the bot runs, falls or turns, and the mosaic goes with it.
Stays on the body after death.
Your own character is not affected.
Settings (F12, Faceblur section)
A toggle for each type: PMCs, scavs, bosses, boss followers, raiders and rogues, everyone else.

Square size, block coarseness, and offset up/forward/right.

Max distance: masks beyond it are not drawn (saves FPS).

Compatibility and Limitations
• SPT 4.1.6 only; other versions have not been tested.

• positioning may not be perfect at very long distances or extreme viewing angles.
