# Paddle Game – Mini GDD (v1)

> Working title. A unique name is needed before any store release.

## Pitch
A fast 2D paddle game: defend your wall, hit the ball past the AI, and be the first to score 3 points.

## Players
- Player 1: human (left paddle)
- Player 2: AI (right paddle)
- Build order: first make the right paddle keyboard-controlled for testing, then replace it with AI.

## Controls
- Move up: **W** or **Up Arrow**
- Move down: **S** or **Down Arrow**
- (Paddles move only up and down.)

## Core loop
Ball launches → hit it back → try to get it past the opponent → score → ball resets → repeat.

## Rules
- Ball touches the opponent's back wall → **+1 point**.
- First to **3 points** wins the match.
- After a match: show the winner and a "Play again" button.

## Art style
Simple shapes (squares and a circle), mostly green and blue.

| Use | Color | Hex |
|---|---|---|
| Background | Dark navy | `#0B1D2A` |
| Player paddle | Green | `#2ECC71` |
| AI paddle | Blue | `#3498DB` |
| Ball, walls, text | Light mint | `#E8F6F3` |

## v1 scope (what we build now)
- [x] Scene with paddles, ball and walls (gray boxes, then colors)
- [x] Player paddle movement (new Input System, Time.deltaTime)
- [x] Ball physics: bounce off paddles and walls
- [x] Goals: ball resets after a goal
- [x] Score + UI (TextMeshPro)
- [x] Simple AI paddle (follows the ball, has a max speed so it can miss)
- [x] Win screen at 3 points + Play again
- [x] Basic sounds (hit, score, victory)

## Later list (v2, NOT now)
- Random power-ups that can help or hurt (e.g. bigger paddle, smaller paddle, faster ball, multi-ball)
- AI difficulty levels
- Main menu
- Screen shake and particles ("juice")

## Done definition for v1
A full match can be played from start to win screen without bugs, and "Play again" works.
