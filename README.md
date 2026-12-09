# The Last Train (終電)

*A Japanese-inspired metro subway rendering showcase*

## Overview

**The Last Train** is a 3D rendering showcase developed in Unity, inspired by the quiet, lonely, and unsettling atmosphere of a Japanese underground metro station during its final late-night train service.

The first-person environment includes an entrance staircase, an empty island platform, railway tunnels, and a stationary subway train. Lighting, surface materials, environmental particles, and post-processing give the station a calm but uneasy atmosphere. Dim tunnel mouths, occasional sparks, drifting floor mist, and a looping ambient track reinforce the feeling of being alone after hours.

The showcase explores how the emptiness of a familiar public space can create a sense of isolation and unease.

## Rendering Features

| Area | Techniques |
| --- | --- |
| Scene lighting | Baked global illumination, mixed and realtime lighting, point lights and spotlights, and selective shadow casting |
| Materials and illumination | PBR materials, albedo and normal maps, metallic and smoothness properties, transparent train windows, reflection probes, light probes, and illuminated ceiling strips |
| Particle systems | Ventilation steam, ambient dust, sparks from faulty ceiling lights, and low floor mist |
| Post-processing | ACES tone mapping, bloom, color adjustments, and vignette. The PC renderer also uses screen-space ambient occlusion. |

## Development Tools

- Unity 6000.6.2f1
- Universal Render Pipeline (URP)
- ProBuilder
- Unity Particle System
- Unity Input System

## Controls

Open `Assets/Scenes/Metro Subway.unity` to explore the showcase in Unity.

| Input | Action |
| --- | --- |
| W, A, S, D | Move |
| Mouse | Look around |
| Space | Jump |
| Escape | Release the cursor |
| Left click | Capture the cursor |

## Project Purpose

Developed as a final output for the GAMEDEV course, **The Last Train** demonstrates scene lighting, materials and illumination techniques, and particle systems in a navigable first-person environment. It uses those techniques to tell the story of a quiet station at the end of service.

