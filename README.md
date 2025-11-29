# Unity World Simulator

A boilerplate project for creating world simulations in Unity 2019.4.41f2.

## Project Structure

```
Assets/
  Scripts/
    - WorldSimulator.cs       # Main simulation controller
    - Entity.cs               # Base class for all entities
    - EntityManager.cs        # Manages all entities in the scene
    - ExampleEntity.cs        # Example entity implementation
    - CameraController.cs     # Camera controls for viewing the simulation
    - UIManager.cs            # UI management
```

## Getting Started

### Setup for Paperspace/Parsec Remote Development

This project is designed to work efficiently on remote machines via Paperspace and Parsec, while being compatible with older local machines (Mac 2014).

### Unity Version

- **Target Version**: Unity 2019.4.41f2 (LTS)
- This version is chosen for compatibility with older hardware while maintaining stability

### Core Components

#### WorldSimulator
The main controller that manages:
- Simulation time and time scale
- World boundaries
- Pause/resume functionality

#### Entity System
- **Entity.cs**: Abstract base class for all simulation entities
- **EntityManager.cs**: Centralized management of all entities
- **ExampleEntity.cs**: Reference implementation showing basic entity behavior

#### CameraController
Free-flying camera with:
- WASD movement
- Q/E for up/down
- Arrow keys for rotation
- Right-click + mouse for mouse look
- Shift for sprint

#### UIManager
Basic UI framework for displaying:
- Simulation time
- Entity count
- FPS counter
- Time scale control
- Pause/Reset buttons

## Controls

- **W/A/S/D**: Move camera
- **Q/E**: Move camera up/down
- **Arrow Keys**: Rotate camera
- **Right Mouse Button**: Mouse look
- **Left Shift**: Sprint

## Development Tips for Remote Work

1. **Version Control**: Keep changes small and commit frequently
2. **Performance**: This boilerplate is optimized for lower-end hardware
3. **Testing**: Test locally before pushing to remote machine
4. **Latency**: Camera controls are responsive even with network latency

## Extending the Simulation

1. Create new entity types by inheriting from `Entity`
2. Implement `Initialize()` and `UpdateEntity()` methods
3. Register entities with `EntityManager`
4. Add custom behavior and interactions

## Next Steps

- Implement specific entity behaviors
- Add physics interactions
- Create spawning systems
- Implement data visualization
- Add save/load functionality

## License

This is boilerplate code - use as needed for your projects.