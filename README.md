# VR Racing Simulation

A VR racing game made in Unity by a team of three for our DMT314 final project. You drive a car around a race track and a snowy track, in VR with a Meta Quest headset, and control it with the keyboard, the Quest controllers or a Logitech G29 steering wheel.

## My part

I was responsible for the mechanics and the controls. The car can be driven with three different controls:

| Control | Scripts and input setup |
|---|---|
| **Keyboard** | `InputManager.cs`: arrow keys / WASD to drive and steer, Space to brake, Left Shift to boost; `CameraManager.cs` switches the camera |
| **Meta Quest controllers** | `VRCarController.cs`, `XRCarControls.inputactions`, `VRControls.inputactions`: thumbsticks, trigger, grip and buttons on the Touch controllers |
| **Logitech G29 steering wheel and pedals** | `DrivingControls.cs`, `DrivingControls.inputactions`, `VRWheelVehicle_NewInput.cs`: steering, throttle and brake, plus menu navigation |

All three drive the same car mechanics: `CarController.cs` (vehicle physics and driving) and `AntiRollBar.cs` (keeps the car stable in corners).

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
