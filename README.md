# AsteroidTestTask

A Unity space shooter game developed as a test task over 2 days (~10-14 hours). The project prioritizes clean code architecture and maintainability over visual polish and gameplay refinement.

<img src="Assets/ReadmeSrc/Gameplay.gif" width="25%"/>

## How to Run

1. Open the project in Unity 6000.2.6f2
2. Open the **BootstrapScene** 
3. Press Play 

## Architecture Overview

### Custom Dependency Injection

The project uses a simple custom DI system via `GameContext` - a static class that holds shared services and runtime data:

- `SaveData` - Persistent level progression data
- `RuntimeData` - Session-specific data (selected level, ship)
- `SaveManager` - Handles save/load operations
- `LevelService` - Manages level generation and progression

### Bootstrapper Pattern

The application flow is controlled by scene's bootstrappers, providing clear initialization sequences:

1. **GameBootstrapper** (Bootstrap scene)
   - Initializes save system and level service
   - Loads the Menu scene
   - Persists across scenes via `DontDestroyOnLoad`

2. **MenuBootstrapper** (Menu scene)
   - Initializes map controller and level start window
   - Sets up UI window manager

3. **GameplayBootstrapper** (Game scene)
   - Instantiates and initializes all gameplay managers
   - Sets up event connections between systems
   - Starts asteroid spawning

### MVC Pattern

The project follows MVC principles where applicable:

- **Models**: Data classes (`ShipData`, `AsteroidData`, `LevelData`, etc.)
- **Views**: UI components (`ShipView`, `ShipHealthView`, `MapLevelView`, etc.)
- **Controllers**: Logic controllers (`ShipController`, `AsteroidsManager`, `GameplayController`, etc.)

### Project Structure

```
Assets/Scripts/Asteroid/
├── Core/
│   ├── Bootstrap/          # Entry point bootstrappers
│   ├── Context/            # GameContext (DI container)
│   └── Services/Level/     # Level generation and management
├── Configs/                # ScriptableObject configurations
├── Datas/                  # Data models and DTOs
├── Gameplay/               # Game logic and entities
│   ├── Asteroids/          # Asteroid spawning and management
│   ├── Bullets/            # Bullet system
│   ├── Player/             # Player ship and controls
│   ├── Level/              # Level background management
│   └── UI/                 # In-game UI
└── Menu/                   # Menu and map system
    ├── Map/                # Level map and markers
    └── Windows/            # UI windows (level start, etc.)
```

## Key Systems

### Level Generation System

Each level has configurable random variables:
- **Asteroids Amount**
- **Asteroids Speed**
- **Asteroids Spawn Delay**

**Generation Logic:**
- First time entering a level: values are generated randomly
- Replaying before completion: values remain the same
- Replaying after completion: new random values are generated

Values are displayed as "???" in the level selection panel until the level is started.

### Save System

- JSON-based serialization via `JsonSaveService`
- Saves level progression (locked/unlocked/completed status)
- Saves generated level parameters
- Persists between application launches

### Gameplay Entities

- **Ship**: Player-controlled via touch/mouse, auto-fires bullets
- **Bullets**: Simple projectiles that destroy asteroids on collision
- **Asteroids**: Spawn from screen edges, move across the screen
- **Health System**: 3 lives, displayed as hearts

### Object Pooling

Asteroids and bullets use object pooling for performance optimization.

## Custom Development Tools

The project uses custom utility libraries (PT.Tools namespace) to accelerate development:
- Debug logging system with categories
- Window management system
- Save/load utilities
- Helper extensions (e.g., random value selection from ranges)
