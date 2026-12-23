# ARISE Care VR
## Immersive Student Wellbeing and Virtual Therapy Space

A complete, production-ready, multiplayer 3D virtual wellbeing environment built for ARISE Care. It provides a peaceful, modern sanctuary for students and facilitators to participate in group reflection circles, guided breathing exercises, and sensory grounding.

---

### Features & Capabilities
1. **Website Embed Ready**: Designed to run seamlessly inside an iframe or canvas in the ARISE Care student and therapist web portals (`/student/sessions/[id]`), communicating via `window.postMessage`.
2. **Dual Client Architecture**:
   - **WebGL / WebXR Embedded Client**: Runs directly in desktop browsers and Meta Quest / WebXR headsets with zero downloads or installations.
   - **Unity 6 LTS C# Project**: Full native project with Netcode for GameObjects, OpenXR, XR Interaction Toolkit, and procedural asset generators.
3. **Real Authoritative Multiplayer**:
   - Host/Server authoritative validation of participant limits (4-8 max) and facilitator privileges.
   - Real-time synchronization of avatar positions, rotations, hand-raise indicators, mute states, and mood card selections.
   - Automated test suite verifying 100% clean disconnection and zero ghost avatars.
4. **AI-Controlled Companions**:
   - `Aria (Welcome Guide)`: Explains navigation and controls.
   - `Milo (Mindfulness Companion)`: Leads 5-4-3-2-1 sensory grounding.
   - `Alex (Peer Participant)`: Simulates peer engagement and circle sharing.
   - `Dr. Elena (Activity Facilitator)`: Announces session phases and guided check-ins.
5. **Interactive Wellbeing Systems**:
   - **Breathing Garden & Animated Orb**: Synchronized 4-7-8, Box (4-4-4-4), and Gentle Deep Breathing with dynamic scale and color shifts (Sage Green, Gold, Teal, Lavender).
   - **Mood Garden**: 4 voluntary 3D mood cards (Peaceful, Grounded, Reflective, Hopeful) with affirmations.
   - **Circular Therapy Seating**: 8 cushioned therapy chairs with snap-to-sit interaction.
   - **Session Board**: 3D whiteboard displaying agenda, active speaker, and 24/7 crisis helplines.
   - **Safety Controls**: Immediate one-click exit and 988 Crisis Lifeline display.

---

### One-Click Launch
To start the multiplayer server, backend mock, and launch two live multiplayer clients side-by-side:
```bat
launch-all.bat
```

### Manual Service Launch
```bash
# 1. Authoritative Multiplayer WebSocket Server (Port 8085)
cd multiplayer-server
npm start

# 2. Mock API Server (Port 3001)
cd backend-mock
node server.js

# 3. Web Client / Embedded Player (Port 8080)
cd web-client
npx serve -l 8080 .
```

### URLs
- **Main 3D Wellbeing Space**: [http://localhost:8080](http://localhost:8080)
- **Website Embed Widget**: [http://localhost:8080/embed-widget.html](http://localhost:8080/embed-widget.html)
- **Multiplayer Health**: [http://localhost:8085/health](http://localhost:8085/health)
- **Backend Mock Health**: [http://localhost:3001/api/health](http://localhost:3001/api/health)

### Running Automated Verification Tests
```powershell
# Multiplayer synchronization test (2 live clients, transforms, hand raise, mood sync, disconnect)
$env:NODE_PATH="e:\DevLogs\VRSPACE\multiplayer-server\node_modules"; node "e:\DevLogs\VRSPACE\tests\multiplayer.test.js"

# Backend API test (sessions, token validation, mood reflection logging)
node "e:\DevLogs\VRSPACE\tests\backend.test.js"

# Unity C# codebase completeness audit
powershell -ExecutionPolicy Bypass -File "e:\DevLogs\VRSPACE\tests\csharp-syntax.test.ps1"
```
