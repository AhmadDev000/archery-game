# Archery-game



A one-screen archery game made in Unity 2022.3 LTS for Android.



&#x20;**How to play**

\- Touch anywhere on the screen and drag \*\*back\*\* (away from the target), then release to fire.

\- A longer drag gives more power, up to a maximum.

\- You have \*\*5 arrows\*\*. Arrows stick into whatever they hit.

\- Scoring: \*\*Bullseye = 10\*\*, \*\*Middle ring = 5\*\*, \*\*Outer ring = 1\*\*, miss = 0.

\- After the 5th arrow lands, a result popup shows your score and a \*\*Retry\*\* button.



&#x20;**Download**

The Android APK is on the \[Releases page](../../releases).

To install: download `archery.apk` on your phone, open it, and allow "Install unknown apps" if asked.



&#x20;**Project info**

\- Unity version: 2022.3 LTS (3D, Built-in Render Pipeline)

\- Platform: Android (IL2CPP, ARM64), landscape

\- Main scripts (in `Assets/Scripts`):

&#x20; - `BowController` - drag to aim, power from drag length, spawns arrows

&#x20; - `Arrow` - physics flight, sticks on hit

&#x20; - `Target` - decides the ring (10 / 5 / 1) from the distance to the centre

&#x20; - `GameManager` - score, arrow count, result popup and Retry



&#x20;**Use of AI tools**

I used \*\*Claude (Anthropic)\*\* as an assistant during this task:

\- Planning the task and the Unity / Android setup steps

\- Writing the C# scripts (`BowController`, `Arrow`, `Target`, `GameManager`)

\- Debugging problems (for example, the arrow collider was set as a trigger, so arrows fell through the ground)



I built the scene, set up the UI, configured the project, and tested the game on my own Android phone.

