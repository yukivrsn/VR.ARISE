# ARISE Care VR
## Immersive Student Wellbeing and Virtual Therapy Space

**ARISE Care VR** is an immersive, multi-platform, multiplayer virtual wellbeing environment designed specifically for student mental health, mindfulness, and peer-support therapy circles.

---

### Key Capabilities
- **Multi-Platform Support**: Runs natively on **Desktop (Windows/Mac)**, **VR Headsets (Meta Quest 2/3/Pro, SteamVR, OpenXR)**, and directly **embedded inside the ARISE Care Web Portal via WebGL/WebXR**.
- **Real Authoritative Multiplayer**: Full networked synchronization for 4 to 8 participants with host/server authority, avatar transforms, hand-raise queue, speaking turns, mute controls, and zero ghost avatars on disconnect.
- **AI-Controlled Wellbeing NPCs**:
  - `Aria (Welcome Guide)`: Orientates visitors and explains keyboard/VR controls.
  - `Milo (Mindfulness Companion)`: Facilitates 5-4-3-2-1 grounding exercises.
  - `Alex (Peer Participant)`: Simulates peer engagement in therapy circles.
  - `Dr. Elena (Activity Facilitator)`: Announces session stages and guides mindful check-ins.
- **Interactive Wellbeing Systems**:
  - **Breathing Garden & Animated Orb**: Synchronized 4-7-8, Box (4-4-4-4), and Gentle Deep Breathing orb that expands, contracts, and shifts colors (Sage Green, Gold, Teal, Lavender).
  - **Mood Garden**: 3D interactive mood cards (Peaceful, Grounded, Reflective, Hopeful) with affirmations and voluntary sharing.
  - **Circular Therapy Seating**: Snaps users to eye level with seated comfort mode.
  - **Session Board**: 3D whiteboard displaying agenda, active topic, and crisis helplines.
  - **Emergency Safety Exit**: Instant one-click departure and 24/7 crisis resource link (988).

---

### Quick Start
To launch the entire stack (multiplayer server, mock backend, web client, and two test client windows):
```bat
launch-all.bat
```

Or run individual components:
```bash
# 1. Authoritative Multiplayer Server
cd multiplayer-server && node server.js

# 2. Mock API Backend
cd backend-mock && node server.js

# 3. Web Client / Embedded Player
cd web-client && npx serve -l 8080 .
```
Open [http://localhost:8080](http://localhost:8080) or [http://localhost:8080/embed-widget.html](http://localhost:8080/embed-widget.html).
