# Backend Integration Guide
## Connecting ARISE Care VR to the Web API

---

### 1. Overview
ARISE Care VR integrates with the existing ARISE Care Next.js / Django platform to authenticate sessions, enforce role privileges, and record voluntary mood check-ins.

When the live backend is unreachable, the client automatically engages the **`MockBackendAdapter`** (Port 3001) so development and local testing proceed uninterrupted.

---

### 2. API Contract

#### A. Session Access Verification
- **Endpoint**: `GET /api/sessions/:sessionId/access`
- **Headers**: `Authorization: Bearer <user_token>`
- **Response**:
```json
{
  "success": true,
  "sessionId": "demo_session_01",
  "userRole": "Facilitator",
  "displayName": "Dr. Elena Vance",
  "joinTicket": "fac_ticket_1739281920",
  "consentGranted": true,
  "roomDetails": {
    "title": "Mindful Stress Management & Peer Connection",
    "maxParticipants": 8
  }
}
```

#### B. Voluntary Mood Check-in
- **Endpoint**: `POST /api/sessions/:sessionId/mood`
- **Body**:
```json
{
  "sessionId": "demo_session_01",
  "userId": "usr_maya_12",
  "moodType": "Grounded",
  "reflectionNote": "Found peace in the breathing garden."
}
```
- **Response**:
```json
{
  "success": true,
  "message": "Reflection recorded privately."
}
```

---

### 3. Server-Authoritative Role Enforcement
- Facilitator permissions (muting all participants, kicking disruptive users, locking the room) are **never trusted on client assertion alone**.
- The server validates that the `joinTicket` begins with `fac_` or was issued to a verified therapist/facilitator account.
- Non-facilitator clients claiming facilitator status are automatically downgraded to `Student`.
