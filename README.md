# CrownControl
Unreal Engine 5.8 C++ system showcasing ***procedural animation*** and ***Control Rig*** systems on NPCs interacting with the world and each other.
I've decided to create this project in my free time to showcase my ***animation programming*** and ***AI programming*** skills. This is work in progress, for already finished projects please refer directly or see GameplayProgrammingSamples.

Started: 25.11.2026

## Development Roadmap

### Animation Instance
- [x] Locomotion
- [ ] Foot dependent locomotion start/stop
- [ ] Foot adjusting to stair steps
- [ ] Leg lift adjusting to terrain curvature
- [ ] Cascading body turning
- [ ] Body weight shifting
- [ ] Ragdoll recovery
- [ ] Procedural hit reactions
- [ ] Ability integration

### Control Rig
- [x] Spine IK
- [ ] Head IK
- [ ] Foot IK
- [ ] Foot planting and locking
- [ ] Arm IK
- [ ] Whole body FK

### AI
- [x] Basic autonomous navigation
- [ ] Dynamic target selection
- [ ] Behaviour Tree integration
- [ ] Ability-driven AI decisions
- [ ] NPC interactions and environmental awareness

## Demonstration

### Control Rig

Custom Control Rig with emphasis on IK controls for procedural animations.

![Spine Control Rig](Docs/Images/ControlRig.png)

### Procedural Spine Rotation

Linearly cascading rotation down to each spine control.

![Spine Control Rig](Docs/Images/LinearSpineControl.png)

### Code Architecture

Custom module adding NPCs with procedural animations.

![Spine Control Rig](Docs/Images/ModuleHierarchy.png)
