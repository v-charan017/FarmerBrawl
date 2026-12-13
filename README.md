# Farmer Brawl

A 3D multiplayer PvP fighting game developed using **Unity 6** and **Netcode for GameObjects**. Players compete against each other in an arena using different attacks, blocking, jumping, and special abilities.

## By

- Varun Sai Golakoti: SE24UCSE242
- Sripella Rishi Sri Bhargav: SE24UCSE038
- Akella Sreshtha: SE24UCSE146
- Gurpreet Singh Virk: SE24UCSE145
- Charan Adithya Vadla: SE24UCSE255

## About the Project

Farmer Brawl is a player-versus-player fighting game designed around real-time multiplayer combat. The project focuses on character movement, combat mechanics, physics-based interactions, animation, and network synchronization.

The game supports a Host–Client multiplayer architecture, allowing two players to connect and fight against each other.

## Features

- **Multiplayer:** Host and Client gameplay using Unity Netcode for GameObjects.
- **Player Movement:** Horizontal movement, jumping, and automatic opponent-facing.
- **Combat System:** Light attacks, heavy attacks, and special attacks.
- **Blocking:** Reduces incoming damage and knockback.
- **Health System:** Players start with 100 health and can be defeated.
- **Special Meter:** Builds through dealing and receiving damage to unlock special attacks.
- **Knockback:** Rigidbody-based physics interactions when players are hit.
- **Character Animations:** Idle, walking, backward walking, jumping, blocking, attacks, hit reactions, and death.
- **Arena Environment:** A 3D fighting environment with a camera and UI.

## Technology Stack

| Technology | Purpose |
|---|---|
| Unity 6 (6000.5.8f1) | Game engine |
| C# | Game logic and scripting |
| Netcode for GameObjects 2.14.0 | Multiplayer networking |
| Unity Transport | Network communication |
| Unity Input System | Keyboard input |
| Rigidbody Physics | Movement and knockback |
| Animator Controller | Character animations |

## Controls

| Key | Action |
|---|---|
| A | Move left |
| D | Move right |
| W | Jump |
| J | Light Attack |
| K | Heavy Attack |
| L | Special Attack |
| S | Block |

### Combat Values

| Attack | Damage | Knockback |
|---|---:|---:|
| Light Attack | 10 | 2.5 |
| Heavy Attack | 25 | 5 |
| Special Attack | 40 | 8 |

- Maximum health: 100 HP.
- Special meter: 100 points.
- Blocking reduces incoming damage by 60%.
- Special attacks require a fully charged meter.

## Project Structure

The main gameplay components are attached to the `PlayerRoot` prefab.

| Script | Responsibility |
|---|---|
| `PlayerMovement.cs` | Player movement, jumping, facing, and movement animations |
| `PlayerCombat.cs` | Reads combat inputs and handles attack requests |
| `CombatStateMachine.cs` | Controls attack and blocking states |
| `HitboxController.cs` | Attack detection, damage registration, and knockback |
| `HealthSystem.cs` | Health management, damage reduction, and death |
| `SpecialMeter.cs` | Special meter accumulation and consumption |
| `FacingController.cs` | Controls character facing direction |
| `NetworkLauncher.cs` | Starts Host and Client networking |

Other project components include the MainArea scene, PlayerRoot prefab, Animator Controller, arena environment, camera, and UI.

## Multiplayer Architecture

The project uses a server-authoritative approach through Netcode for GameObjects.

- The Host acts as the server and processes important gameplay operations.
- Clients send movement, attack, and blocking requests to the server.
- Health, special meter, and combat states are synchronized using NetworkVariables.
- RPCs communicate actions such as attack requests and animation triggers.
- Rigidbody-based movement and knockback are handled through the networked player objects.

The game was tested using two computers connected through the same Wi-Fi network, with one running as Host and the other as Client.

## How to Run the Project

### Requirements

- Unity Hub
- Unity Editor 6000.5.8f1
- Required Unity packages, including Netcode for GameObjects and Unity Transport

### Setup

1. Clone or download this repository.
2. Open Unity Hub.
3. Select **Add Project from Disk** and choose the project folder.
4. Open the project using Unity 6000.5.8f1.
5. Open the `MainArea` scene from `Assets/Scenes`.
6. Ensure the NetworkManager has the `PlayerRoot` prefab assigned as its Player Prefab.
7. Press Play and start the Host using the NetworkLauncher.
8. Build and launch another instance of the game as a Client.

### Connecting Two Computers

For LAN multiplayer:

- Configure the Host listen address as `0.0.0.0`.
- Use port `7777`.
- Configure the Client's server address using the Host computer's local IPv4 address.
- Ensure both computers are connected to the same network and the port is accessible.

## Third-Party Assets

The project uses externally sourced assets for its environment, characters, and animations.

- [Adobe Mixamo](https://www.mixamo.com/) – Character animations.
- [Unity Asset Store](https://assetstore.unity.com/) – Arena and environment assets.

Individual asset packages and their original creators should be credited according to their respective licenses.

## Future Improvements

- Round management and match reset.
- Victory and defeat screens.
- Player respawning.
- Additional combat animations and abilities.
- Improved combat feedback and effects.
- Additional multiplayer gameplay improvements.

## Project Information

**Project:** Farmer Brawl  
**Engine:** Unity 6  
**Genre:** 3D PvP Fighting Game  
**Multiplayer:** Host–Client  
**Language:** C#
