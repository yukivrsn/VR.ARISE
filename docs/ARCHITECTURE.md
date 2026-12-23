# Architecture & System Design
## ARISE Care VR Sanctuary

### 1. High-Level Architecture Overview

```mermaid
graph TD
    subgraph Client Environments
        WebClient["Web Embedded Client (WebGL / WebXR)"]
        UnityStandalone["Unity 6 LTS Standalone (PCVR / Desktop)"]
        QuestHeadset["Meta Quest / WebXR Headset"]
    end

    subgraph Realtime Networking Layer
        MPServer["Authoritative Multiplayer Server (Port 8085)"]
        RoomState["Room State Manager (4-8 Cap, Authoritative Roles)"]
        BotService["AI Companion Coordinator (Aria, Milo, Alex, Dr. Elena)"]
    end

    subgraph ARISE Care Web Platform
        NextWeb["ARISE Care Next.js Portal (Port 3000)"]
        SessionAPI["Sessions & Access API (/api/sessions)"]
        PostgresDB["PostgreSQL / Prisma Database"]
    end

    WebClient -->|WebSocket| MPServer
    UnityStandalone -->|Netcode / WS| MPServer
    QuestHeadset -->|WebXR / WebSocket| MPServer

    MPServer --> RoomState
    MPServer --> BotService

    WebClient <-->|window.postMessage Bridge| NextWeb
    UnityStandalone -->|HTTP REST Client| SessionAPI
    SessionAPI --> PostgresDB
```

---

### 2. Core Subsystems

#### A. Networking Subsystem
- **Authoritative Topology**: All sensitive room actions (facilitator role assignment, room locking, phase transitions, participant removal) require server validation.
- **Client Interpolation**: Remote avatars interpolate position and yaw angles using delta lerping, ensuring smooth 60fps visuals even under variable network latency.
- **Ghost Avatar Elimination**: On socket termination or sudden disconnect, the server immediately frees the slot and broadcasts `player_left`, removing the avatar across all instances.

#### B. Procedural 3D Environment Generation
- **Counselling Pavilion**: 8 timber columns arranged in a 6.8m radius with domed perimeter beams and soft natural lighting.
- **Circular Therapy Seating**: 8 cushioned therapy chairs angled inward toward the focal point.
- **Central Breathing Garden**: Floating procedural geodesic sphere with smooth sine-eased expansion/contraction and dual-layer glowing aura.
- **Mood Garden Terrace**: Interactive 3D cards displaying affirmations ("Peaceful", "Grounded", "Reflective", "Hopeful").
- **Reflection Pond**: Gentle blue water feature with river stepping stones.

#### C. AI-Controlled Companions
- Four distinct bots with deterministic finite-state behavior (`Idle`, `Walking`, `Greeting`, `Speaking`, `Activity`):
  1. **Aria (Welcome Guide)**: Explains keyboard & VR controls and orientates visitors.
  2. **Milo (Mindfulness Companion)**: Facilitates the 5-4-3-2-1 sensory grounding exercise.
  3. **Alex (Peer Participant)**: Simulates peer reflections to model supportive group dynamics.
  4. **Dr. Elena (Activity Facilitator)**: Announces transitions between breathing, mood check-ins, and circle sharing.

#### D. Safety and Clinical Boundaries
- **Non-Clinical Boundary**: Explicitly non-diagnostic. Does not infer mental health conditions or issue psychological assessments.
- **Personal Comfort Bubble**: Prevents avatars from clipping into the user's personal space (1.0m radius).
- **Immediate Safety Exit**: Persistent single-click departure that immediately terminates the session.
- **Crisis Helpline**: Prominent 24/7 crisis resources (988 Lifeline and Crisis Text Line 741741) displayed on the Session Board and safety panel.
