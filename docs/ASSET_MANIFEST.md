# Asset Manifest & Licenses

All 3D models, textures, animations, shaders, and procedural geometry in ARISE Care VR are **original procedural constructions** or use open, permissive licenses.

---

### Procedural Asset Catalog

| Asset | Source / Generator | Material / Shader | Collision | Notes |
| :--- | :--- | :--- | :--- | :--- |
| **Counselling Pavilion** | `ProceduralMeshUtility` / `EnvironmentBuilder` | Warm Timber (URP Lit) | Capsule & Box | 8 circular pillars, domed roof ring, open air |
| **Therapy Chairs** | `ProceduralEnvironmentBuilder` | Soft Sage Cushion + Wood Base | BoxCollider | 8 chairs in 3.4m radius circle; snap-to-sit |
| **Breathing Orb** | `BreathingOrbController` / `BreathingOrb.js` | Dual-layer Emissive + Wireframe Aura | SphereCollider | Dynamically scales and shifts color (Sage/Gold/Teal/Lavender) |
| **Mood Cards** | `InteractiveMoodCard.cs` / `environment.js` | Matte Tinted Acrylic | BoxCollider | 4 cards: Peaceful, Grounded, Reflective, Hopeful |
| **Session Board** | `SessionBoardController` / `environment.js` | Wood Posts + White Enamel Panel | BoxCollider | High visibility 3D display for session agenda |
| **Reflection Pond** | `ProceduralEnvironmentBuilder` | Semi-transparent Turquoise Water | MeshCollider | Includes 5 stepping stones |
| **Botanical Trees** | `ProceduralEnvironmentBuilder` | Natural Wood + Clustered Soft Foliage | CapsuleCollider | 6 stylized trees perimeter boundary |

---

### External Libraries & Dependencies

| Dependency | Version | License | Purpose |
| :--- | :--- | :--- | :--- |
| **Three.js** | r128 | MIT License | High-performance WebGL / WebXR rendering in browser |
| **ws (Node.js)** | 8.18.0 | MIT License | Real-time WebSocket server for multiplayer room state |
| **Unity Netcode for GameObjects** | 1.12.0 | Unity Companion License | Native C# networked transform & variable synchronization |
| **Unity XR Interaction Toolkit** | 3.3.2 | Unity Companion License | 6DOF VR controller tracking & interactors |
| **Unity OpenXR Plugin** | 1.16.1 | Unity Companion License | Multi-headset runtime compatibility |
| **Unity Universal Render Pipeline (URP)**| 17.3.0 | Unity Companion License | Optimized rendering for standalone VR and desktop |
