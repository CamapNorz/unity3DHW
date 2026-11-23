# NIGHTFALL v05 UI

Scope: refine the existing Unity game interface; retain the NIGHTFALL identity,
purple/crimson effects, five-minute rules, seven upgrades, original models and
the course-required native Slider/Text components. No website or product rebrand.

Reference: Vampire Survivors HUD and level-up screenshots. Adopt the information
hierarchy (thin full-width XP bar, central timer, compact equipment and counters,
icon-led upgrade choices), without copying its art or introducing gold/currency
that this game does not have.

The battlefield leads. HUD remains at the perimeter. Modal choices pause time;
each choice has a name, effect, current-to-next comparison and 1/2/3 shortcut.
Native buttons support mouse, keyboard focus and Input System UI navigation.

Palette: near-black plum surfaces, warm ivory text, aged-gold frame and focus,
crimson HP/damage, blue XP. No green. Existing 3D scene and camera remain intact.

Typeface: installed Windows CJK font for Traditional Chinese, Georgia for the
existing English NIGHTFALL wordmark. Fonts are runtime system references rather
than copied OS font files. Original vector UI glyphs share a 32-unit grid.

Verify in one combined visual pass across welcome, battle HUD, upgrade, pause,
victory/defeat and 16:9 display sizes; make one batch of corrections, then confirm.
Mechanical web CSS detection does not apply to these Unity C# native surfaces.
