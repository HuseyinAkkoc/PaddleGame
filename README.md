# Paddle Game

A 2D paddle game against a computer opponent, made in **Unity 6** as my first complete game project.

▶️ **Play in your browser:** https://huseyinakkoc.itch.io/paddle-game

![Paddle Game cover](ItchPage/Cover_630x500.png)

## How to play
- Move the green paddle with **W / S** or **Up / Down**
- Don't let the ball get past you
- First to **3 points** wins

## Features
- Player paddle using the **new Input System**, clamped between the walls
- Computer opponent that follows the ball with `Mathf.MoveTowards` and a speed limit
- Ball physics with `Rigidbody2D`; the ball speeds up on every paddle hit and resets after a goal
- Goals with trigger colliders that report to a single `ScoreManager`
- Score UI with TextMeshPro, win screen, Play Again and Main Menu buttons
- Start menu with an instructions panel
- Sound effects through an `AudioManager` (`AudioSource.PlayOneShot`)
- Web build published on itch.io

## Scripts
| Script | Responsibility |
|---|---|
| `PlayerPaddleMovement` | Reads input and moves the player paddle |
| `AiPaddleMovement` | Moves the computer paddle towards the ball |
| `Ball` | Launches the ball, speeds it up, resets it after a goal |
| `Goal` | Detects the ball and tells the `ScoreManager` who scored |
| `ScoreManager` | Keeps the score, checks the winner, handles Play Again / Main Menu |
| `AudioManager` | Plays the hit, goal and victory sounds |
| `StartSceneButtons` | Start menu: Play and the instructions panel |

## Screenshots
![Screenshot 1](ss/Screenshot%202026-12-17%20223822.png)
![Screenshot 2](ss/Screenshot%202026-12-17%20223922.png)
![Screenshot 3](ss/Screenshot%202026-12-17%20224004.png)
![Screenshot 4](ss/Screenshot%202026-12-17%20224038.png)

## Built with
Unity 6 (6000.0.33f1) · C# · Universal 2D (URP) · New Input System · TextMeshPro

## Open the project
1. Clone this repository
2. Open the folder in Unity Hub with Unity 6000.0.33f1 or newer
3. Open `Assets/Scenes/START.unity` and press Play

## Note about sounds
Two sound effects (Goal, Victory) are from Pixabay and are **not included** in this repository because their licence does not allow sharing the files on their own. If you open the project, assign your own clips to the empty fields on the `AudioManager` object. See `Assets/Audio/Credits.txt` for all sound sources.
