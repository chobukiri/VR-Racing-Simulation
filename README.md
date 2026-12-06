# VR Racing Simulation

A VR racing game made in Unity by a team of three for our DMT314 final project. You drive a car around a race track and a snowy track, with a Meta Quest headset and a Logitech G29 steering wheel or VR controllers.

## My part

I was responsible for the mechanics and the controls:

- **Car driving** (`Assets/Car Scripts/`): car controller, VR car controller, wheel vehicle with Unity's new Input System, anti-roll bar, camera switching.
- **Controls** (`DrivingControls.inputactions`, `XRCarControls.inputactions`, `VRControls.inputactions`): steering wheel, pedals and VR controller input.

## Also in this repo

- **Two tracks** (`Assets/Race Track Scenes/`, `Assets/Snowy Track Scenes/`): the levels in the build.
- **Laps** (`LapManager.cs`, lap prefabs), props, terrain and engine sounds.

## Built with

- Unity 2022.3.21f1, Universal Render Pipeline, C#
- XR Interaction Toolkit, OpenXR, Oculus XR plugin (Meta Quest)
- Unity Input System (Logitech G29 wheel and pedals)

## Opening the project

This repo has only my own work. The models, textures and environments came from Asset Store packs, which can't be shared here. To open the scenes with everything in place, import these packs into `Assets/`:

- ANGRY MESH
- Terrain Sample Assets
- Prototype Collection
- Race Tracks Pack
- Modern City
- Animated Trees Package
- Unlock Assets (U_CC04 car)
- Azerilo Car Model No.1201
- Fantasy Skybox FREE
- EasyRoads3D
- Standard Assets (terrain textures)
- PolygonPi Fence Layout
- XR Interaction Toolkit Starter Assets (sample, from the Package Manager)

Without them, the scripts and scenes still open, but some objects show up pink or missing.
