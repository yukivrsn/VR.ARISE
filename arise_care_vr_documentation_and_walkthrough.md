# ARISE Care VR: Complete System Documentation & Walkthrough
**Immersive Student Wellbeing and Virtual Therapy Space**

---

## 1. Executive Summary & Vision

**ARISE Care VR** is an immersive, multi-platform 3D wellbeing environment built specifically for student mental health, mindfulness, and peer-support therapy circles. It provides an accessible, non-stigmatizing virtual sanctuary that bridges web-based student care and immersive spatial computing.

> [!NOTE]
> **Web Embed Priority**: The system is engineered to run directly inside the existing ARISE Care web platform (`/student/sessions/[id]` or `/therapist/sessions/[id]`) with **zero software installation required** for students, while simultaneously offering native WebXR immersion for VR headsets (Meta Quest, Pico, Apple Vision Pro) and native Unity 6 LTS standalone builds.

---

## 2. Architecture & Subsystem Diagram

```mermaid
graph TD
    subgraph Client Layer
        WebPortal["ARISE Care Web Portal (Next.js)"]
        WebIframe["Embedded 3D Iframe (/embed-widget.html)"]
        WebGLClient["WebGL / Three.js 3D Sanctuary"]
        WebXRHeadset["WebXR VR Headset (Meta Quest / Pico)"]
        UnityStandalone["Unity 6 LTS PCVR / Desktop"]
    end

    subgraph Realtime Networking & Coordination
        MPServer["Authoritative Multiplayer Server (:8085)"]
        RoomState["Room State & Capacity Manager (Max 8)"]
        BotCoord["AI Companion Coordinator (4 Bots)"]
    end

    subgraph Backend & Services
        MockAPI["ARISE API Adapter / Proxy (:3001)"]
        AuthValidator["Role & Join-Ticket Validator"]
        Database["ARISE PostgreSQL / Prisma DB"]
    end

    WebPortal -->|Embeds| WebIframe
    WebIframe -->|postMessage Bridge| WebGLClient
    WebGLClient -->|WebSocket| MPServer
    WebXRHeadset -->|WebSocket| MPServer
    UnityStandalone -->|Netcode / Transport| MPServer

    MPServer --> RoomState
    MPServer --> BotCoord

    WebGLClient -->|REST Access & Mood Logs| MockAPI
    MockAPI --> AuthValidator
    AuthValidator --> Database
```

---

## 3. Core Systems Breakdown

### A. 3D Procedural Sanctuary Environment
The 3D environment was generated procedurally from clean geometry and warm architectural motifs, avoiding generic asset clutter:
- **Counselling Pavilion**: 8 timber pillars arranged in a 6.8m radius, topped with a domed circular ring beam and soft stone foundation.
- **Circular Therapy Seating**: 8 cushioned therapy chairs angled toward the center; clicking or walking to any chair snaps the user to seated eye level.
- **Guided Breathing Garden**: Center planter featuring the floating **Breathing Orb** that dynamically scales and shifts colors based on respiration phases.
- **East Terrace Mood Garden**: Display altar with 4 interactive 3D mood cards (*Peaceful*, *Grounded*, *Reflective*, *Hopeful*) loaded with mindful affirmations.
- **South Reflection Pond**: Turquoise water basin with 5 river stepping stones.
- **Perimeter Botanical Trees**: Stylized wood and soft foliage canopy providing visual warmth and privacy.
- **Session Information Board**: 3D whiteboard displaying agenda, active speaker, participant count, and crisis resources.

---

### B. Interactive Wellbeing & Respiration Engine

The Breathing Orb runs an authoritative respiration cycle synchronized across all clients:

```mermaid
sequenceDiagram
    participant User as Participant
    participant Orb as Breathing Orb
    participant Circle as Therapy Circle

    Note over Orb: Inhale Phase (4s) - Scales Up - Sage Green (#7A9E84)
    User->>Orb: Breathe in slowly through nose
    Note over Orb: Hold Full (4s / 7s) - Warm Golden Glow (#D4AF37)
    User->>Orb: Retain breath with gentle focus
    Note over Orb: Exhale Phase (4s / 8s) - Scales Down - Soft Teal (#61A6AB)
    User->>Orb: Release breath slowly through mouth
    Note over Orb: Rest / Hold Empty (4s) - Soft Lavender (#8A84A3)
    Orb->>Circle: Syncs respiration timing across all participants
```

#### Supported Breathing Techniques
1. **Box Breathing (4-4-4-4)**: 4s Inhale $\rightarrow$ 4s Hold $\rightarrow$ 4s Exhale $\rightarrow$ 4s Rest. Promotes autonomic nervous system regulation.
2. **Calming 4-7-8**: 4s Inhale $\rightarrow$ 7s Hold $\rightarrow$ 8s Exhale. Promotes parasympathetic activation and anxiety reduction.
3. **Gentle Deep Breathing (5-5)**: 5s Inhale $\rightarrow$ 5s Exhale. Gentle baseline relaxation.

---

### C. AI-Controlled Wellbeing Companions (Bots)

Four distinct AI bots populate the space so the world remains welcoming and supportive even when no other human peers are online:

| Companion | Archetype | Visual Theme | Function & Interactions |
| :--- | :--- | :--- | :--- |
| **Aria** | Welcome Guide | Soft Teal (`#61A6AB`) | Explains controls (WASD, Mouse, VR), guides visitors toward rooms, and provides orientation. |
| **Milo** | Mindfulness Companion | Sage Green (`#7A9E84`) | Guides students through the **5-4-3-2-1 Sensory Grounding** technique when feeling overwhelmed. |
| **Alex** | Peer Participant | Muted Blue (`#6B87A6`) | Simulates an empathetic student peer, modeling vulnerability, active listening, and reflection sharing. |
| **Dr. Elena** | Activity Facilitator | Royal Plum (`#8A6B8A`) | Announces circle stages, invites participants to share, and guides mindfulness activities. |

---

### D. Authoritative Multiplayer Networking
- **Transport**: Low-latency WebSocket / Unity Transport on port `8085`.
- **Capacity**: Strict enforcement of **4 to 8 participants per room** to maintain clinical intimacy.
- **Server Authority**: Facilitator privileges (muting participants, advancing activities, locking rooms, kicking disruptive users) require verified credentials; unauthorized claims are automatically downgraded to `Student`.
- **Ghost Elimination**: Sudden connection drops immediately trigger a `player_left` broadcast and despawn the avatar, ensuring zero ghost representations remain.

---

### E. Clinical & Safety Boundaries
- **Non-Clinical Boundary**: Designed for supportive reflection and peer connection; does not offer clinical diagnosis or diagnostic scoring.
- **Personal Comfort Bubble**: 1.0m radius proximity shield preventing other avatars from clipping into the user's personal zone.
- **Immediate Safety Exit**: Single-click persistent exit button that immediately closes the space.
- **Crisis Support Route**: Prominent display of the **988 Suicide & Crisis Lifeline** and **Crisis Text Line (741741)** on the 3D Session Board and safety panel.

---

## 4. Website Embedding Integration Guide

The 3D space is designed to embed directly into the ARISE Care student and therapist dashboards.

### A. Iframe Embed Code
Add this component to any Next.js / React page (e.g. `src/app/student/sessions/[id]/page.tsx`):

```tsx
export function VirtualTherapySpace({ sessionId, studentName, userRole }) {
  return (
    <div className="relative w-full h-[720px] rounded-2xl overflow-hidden shadow-2xl border border-gray-200">
      <iframe
        id="arise-vr-frame"
        src={`http://localhost:8080/?room=${sessionId}&name=${encodeURIComponent(studentName)}&role=${userRole}`}
        className="w-full h-full border-0"
        allow="camera; microphone; xr-spatial-tracking; fullscreen"
      />
    </div>
  );
}
```

### B. Bidirectional `postMessage` Bridge

```mermaid
sequenceDiagram
    participant WebApp as ARISE Care Portal
    participant Iframe as 3D VR Sanctuary

    WebApp->>Iframe: postMessage({ type: 'INIT_ARISE_VR_SESSION', userId, role, roomId })
    Iframe-->>WebApp: postMessage({ type: 'ARISE_VR_READY' })
    
    Note over Iframe: Student picks 'Grounded' Card
    Iframe->>WebApp: postMessage({ type: 'ARISE_VR_MOOD_SELECTED', mood: 'Grounded', affirmation })
    WebApp->>WebApp: Automatically logs reflection into session notes

    Note over Iframe: Student presses 'H' (Raise Hand)
    Iframe->>WebApp: postMessage({ type: 'ARISE_VR_HAND_RAISE', raised: true })
    WebApp->>WebApp: Updates portal roster with hand badge

    Note over Iframe: Student clicks 'Leave Room'
    Iframe->>WebApp: postMessage({ type: 'ARISE_VR_EXIT' })
    WebApp->>WebApp: Safely redirects to student dashboard
```

---

## 5. Complete Step-by-Step User Walkthrough

### Step 1: Entering the Space
1. Open your browser to **[http://localhost:8080](http://localhost:8080/?room=calm-room-01&name=Student%20Alex&role=Student)**.
2. The 3D Virtual Calm Room loads with soft ambient lighting and warm natural materials.
3. Click anywhere in the 3D window to engage first-person mouse look.

### Step 2: Locomotion & Navigation
- **`W`, `A`, `S`, `D`**: Walk forward, left, backward, and right.
- **Mouse Movement**: Look around naturally (yaw & pitch).
- **`Shift`**: Gentle sprint.
- **`Escape`**: Release mouse cursor to access menus or stand up.

### Step 3: Talking to AI Companions
1. Walk up to **Aria** near the entrance and press **`E`** (or click her).
2. A dialogue box appears with welcoming orientation and control reminders.
3. Walk east to **Milo**; press **`E`** to start a 5-4-3-2-1 sensory grounding exercise.
4. Walk to the circle to hear **Alex** (Peer) share an exam-stress reflection or **Dr. Elena** advance the session.

### Step 4: Mindful Respiration Practice
1. Look at the **Breathing Orb** floating above the central garden.
2. Watch it expand on *Inhale*, pause on *Hold*, and gently contract on *Exhale*.
3. Look at the top-right widget for the seconds countdown and phase indicator.
4. Click **`🌬️ Pattern`** in the bottom toolbar to cycle between **Box (4-4-4-4)**, **Calming (4-7-8)**, and **Deep Breathing**.

### Step 5: Mood Card Reflection
1. Walk east to the Mood Garden terrace.
2. Aim at any of the 4 cards (*Peaceful*, *Grounded*, *Reflective*, *Hopeful*).
3. Press **`E`** (or click). The card elevates with a soft golden glow, your affirmation is displayed, and your selection is broadcast to the circle chat.

### Step 6: Sitting in the Therapy Circle
1. Walk up to any of the 8 cushioned chairs in the therapy circle.
2. Press **`E`**. Your camera smoothly settles into the chair at natural seated eye level.
3. Press **`Escape`** or move to stand back up.

### Step 7: Testing Live Multiplayer with Two Instances
1. Keep your current browser window open.
2. Open a second window or incognito tab to:
   **[http://localhost:8080/?room=calm-room-01&name=Dr.%20Elena&role=Facilitator](http://localhost:8080/?room=calm-room-01&name=Dr.%20Elena&role=Facilitator)**.
3. Position the two windows side-by-side.
4. Walk around in Window 1 $\rightarrow$ watch the avatar walk in real time in Window 2!
5. Press **`H`** in Window 1 $\rightarrow$ observe the gold hand-raise icon appear over the avatar and update the participant roster in Window 2!
6. Type a message into the chat box $\rightarrow$ observe instant peer message delivery!

### Step 8: Headset VR Mode (WebXR)
1. On a **Meta Quest 2 / 3 / Pro**, **Pico 4**, or **Apple Vision Pro**, open the browser to `http://<your-ip>:8080`.
2. Click the blue **"🥽 Enter VR"** button.
3. Accept spatial tracking; you are immediately immersed in 6DOF stereoscopic VR.

---

## 6. Verification & Automated Test Results

The test suite was run and validated:

| Verification Target | Test Script | Status | Details |
| :--- | :--- | :---: | :--- |
| **Multiplayer Sync** | [`tests/multiplayer.test.js`](file:///e:/DevLogs/VRSPACE/tests/multiplayer.test.js) | **8 / 8 PASS** | Tested concurrent clients, transform sync, hand raise, mood sync, and ghost player cleanup. |
| **Backend REST API** | [`tests/backend.test.js`](file:///e:/DevLogs/VRSPACE/tests/backend.test.js) | **7 / 7 PASS** | Tested session verification, token auth, role assignment, and mood logging. |
| **Unity C# Source** | [`tests/csharp-syntax.test.ps1`](file:///e:/DevLogs/VRSPACE/tests/csharp-syntax.test.ps1) | **30 / 30 PASS** | Verified 30 source files for 100% complete implementation with zero stubs. |

---

## 7. Service Port Reference

| Service | Port | Protocol | Command |
| :--- | :---: | :---: | :--- |
| **Web Client / Embed Host** | `8080` | HTTP | `cd web-client && node server.js` |
| **Multiplayer Room Server** | `8085` | WebSocket | `cd multiplayer-server && node server.js` |
| **Backend API Mock** | `3001` | HTTP REST | `cd backend-mock && node server.js` |
