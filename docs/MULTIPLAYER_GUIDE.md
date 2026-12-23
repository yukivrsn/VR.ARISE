# Multiplayer Networking Guide

This guide describes how to configure, run, and test multiplayer networking for **ARISE Care VR**.

---

## 1. Architecture & Protocol
- **Transport**: WebSocket / Netcode Unity Transport
- **Default Port**: `8085`
- **Topology**: Server-Authoritative Host-Relay
- **Participant Capacity**: 4 to 8 concurrent human participants per room.

---

## 2. Testing Two Concurrent Instances

To verify multiplayer synchronization between two distinct clients:

### Step 1: Start the Multiplayer Server
```bash
cd e:\DevLogs\VRSPACE\multiplayer-server
node server.js
```

### Step 2: Open Client Instance 1 (Facilitator)
Open a browser window or tab to:
```
http://localhost:8080/?room=calm-01&name=Dr.%20Elena&role=Facilitator
```

### Step 3: Open Client Instance 2 (Student Participant)
Open a second browser window (e.g. Incognito or side-by-side) to:
```
http://localhost:8080/?room=calm-01&name=Student%20Maya&role=Student
```

### Step 4: Verify Live Synchronization
1. **Movement**: Move with `WASD` in Client 2. Observe the avatar moving in real-time in Client 1's view.
2. **Hand Raise**: Press `H` or click "Raise Hand" in Client 2. Observe the gold hand badge appear above Maya's avatar and the roster indicator update in Client 1.
3. **Mood Selection**: Walk to the Mood Garden on the east terrace and click the "Grounded" card. Client 1 receives the reflection announcement in the chat log.
4. **Circular Seating**: Click any therapy chair to sit down. Client 1 sees Maya seated at eye level.
5. **Disconnect Cleanup**: Close Client 2's tab. Client 1 immediately sees Maya despawn without any lingering ghost avatars.

---

## 3. Automated Test Verification
You can execute the automated multiplayer test suite at any time:
```powershell
$env:NODE_PATH="e:\DevLogs\VRSPACE\multiplayer-server\node_modules"
node "e:\DevLogs\VRSPACE\tests\multiplayer.test.js"
```
Output:
```
[PASS] Client A joined room with correct selfId
[PASS] Client A assigned host privileges
[PASS] Server initialized 4 default NPC companions in room
[PASS] Client A received real-time broadcast of Client B joining
[PASS] Client A received Client B hand-raise sync
[PASS] Client A received synchronized Mood Card selection from Client B
[PASS] Client A received position & rotation transform sync from Client B
[PASS] Client A received player_left event: Ghost avatar cleanly removed on disconnect
```
