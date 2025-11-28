# Unity AI Fruit Ninja - .NET Conf Thailand Demo

This project is a demonstration created for **.NET Conf Thailand** to showcase Unity's AI inference capabilities combined with computer vision for educational purposes.

## Overview

This is an interactive Fruit Ninja game controlled by **right wrist tracking** using a webcam and YOLO pose estimation. Players slice falling fruits using their wrist movements detected through the camera, demonstrating real-time AI inference in Unity.

## Features

- **Real-time Pose Detection**: Uses Unity Sentis (AI Inference) with YOLO pose estimation model
- **Webcam Integration**: Live camera feed for pose tracking
- **Wrist-Controlled Gameplay**: Right wrist position controls the blade
- **Object Pooling**: Efficient fruit spawning and management
- **Timer-Based Gameplay**: Score as many points as possible within the time limit

## Technical Stack

- **Unity 6** (Version 6000.0.62f1)
- **Unity Sentis** (`com.unity.ai.inference`) for AI model inference
- **Universal Render Pipeline (URP)**
- **C# Scripts** for game logic and AI integration

## Core Components

### AI & Computer Vision
- `PersonDetection.cs` - Main AI inference handler
- `YoloUtil.cs` - YOLO model output parsing utilities
- `WebcamFeedController.cs` - Camera feed management
- `GUIAnnotate.cs` - Visual debugging for pose detection

### Gameplay
- `Blade.cs` - Wrist-controlled slicing mechanism
- `Fruit.cs` - Sliceable fruit objects with physics
- `Spawner.cs` - Object pooling and fruit generation
- `GameManager.cs` - Game state and timer management

## Educational Purpose

This project demonstrates:
- Integration of AI models in Unity using Sentis
- Real-time computer vision applications
- Converting model coordinates to Unity world space
- Object pooling patterns in Unity
- Event-driven architecture with UnityEvents

## Acknowledgments

Some Fruit Ninja game mechanics and scripts are adapted from the excellent tutorial by **Zigurous**:
- 🔗 **Source**: [Unity Fruit Ninja Tutorial](https://github.com/zigurous/unity-fruit-ninja-tutorial)
- Special thanks for the foundational game logic and physics implementation

## Setup Instructions

1. Clone this repository
2. Open in Unity 6 or later
3. Ensure webcam permissions are granted
4. Assign the AI model asset in the PersonDetection component
5. Configure the spawner with fruit prefabs
6. Connect UI elements to GameManager

## Usage

1. Position yourself in front of the camera
2. Raise your right wrist to control the blade
3. Move your wrist to slice falling fruits
4. Score points within the time limit

---

**Created for .NET Conf Thailand - Educational Demo Only**

This project is intended for educational and demonstration purposes to showcase Unity's AI inference capabilities and is not intended for commercial use.
