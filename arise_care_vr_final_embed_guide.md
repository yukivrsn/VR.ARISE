# ARISE Care VR: Final Website Embedding & Integration Guide
**Step-by-Step Instructions to Embed the 3D Wellbeing Space into Your React Website**

---

## 1. Quick Overview

**ARISE Care VR** is built as a web-native 3D spatial computing environment (Three.js + WebXR + WebSocket multiplayer). You do **not** need to install Three.js, Unity plugins, or heavy dependencies in your separate React GitHub repository.

You can connect it to your React site in two ways:
- **Option A (All-in-One)**: Copy the static files into your React repo's `public/` directory.
- **Option B (Hosted Micro-Frontend)**: Host the 3D client on Vercel/Netlify/Render and load its URL in an iframe.

---

## 2. Option A: Embedding via Your React Repo's `public/` Folder

This is the fastest method with **zero external hosting required**:

### Step 1: Copy the Static Folder
In your external React repository:
1. Navigate to the `public/` folder.
2. Create a folder named `vr-space`.
3. Copy all files from `e:\DevLogs\VRSPACE\web-client\` into `your-react-repo/public/vr-space/`:

```
your-react-repo/
├── public/
│   └── vr-space/
│       ├── index.html
│       ├── css/
│       │   └── style.css
│       └── js/
│           ├── app.js
│           ├── breathing-orb.js
│           ├── environment.js
│           ├── networking.js
│           ├── npcs.js
│           └── three.min.js
├── src/
```

### Step 2: Commit and Run
Once committed, your React site will automatically serve the 3D environment at `/vr-space/index.html`.

---

## 3. Option B: Hosting as a Standalone Service

If you want to keep the 3D spatial project in its own deployment:

1. **Deploy Web Client** (Vercel, Netlify, or GitHub Pages):
   - Set the root directory to `web-client/`.
   - Publish directory: `.`
2. **Deploy Multiplayer Server** (Render, Railway, or Fly.io):
   - Runtime: Node.js
   - Build Command: `npm install`
   - Start Command: `node server.js`
   - Port: `8085` (or mapped to `443` via WSS)
3. Your embed URL will look like:
   `https://your-vr-sanctuary.vercel.app/?room=ROOM_ID&name=USER_NAME&server=wss://your-ws.onrender.com`

---

## 4. The Drop-In React Component (`AriseVRSpace.jsx` / `.tsx`)

Add this component directly to your React project (`src/components/AriseVRSpace.jsx`):

```jsx
import React, { useEffect, useState } from "react";

/**
 * AriseVRSpace Component
 * Embeds the 3D virtual therapy space into any React page.
 *
 * @param {string} vrUrl - Path to static files (e.g. "/vr-space/index.html") or hosted domain
 * @param {string} roomId - Session or Room identifier
 * @param {string} userName - Participant name
 * @param {string} userRole - "Student" | "Facilitator" | "Therapist"
 * @param {string} wsServer - Optional custom WebSocket server (e.g. "wss://your-server.com")
 * @param {function} onMoodSelected - Fires when participant selects a mood card
 * @param {function} onHandRaised - Fires when hand is raised/lowered
 * @param {function} onExit - Fires when participant clicks Leave Room
 */
export default function AriseVRSpace({
  vrUrl = "/vr-space/index.html",
  roomId = "calm-room-01",
  userName = "Student",
  userRole = "Student",
  wsServer = "",
  onMoodSelected = () => {},
  onHandRaised = () => {},
  onExit = () => {}
}) {
  const [activeMood, setActiveMood] = useState(null);

  // Construct iframe source with query parameters
  const serverParam = wsServer ? `&server=${encodeURIComponent(wsServer)}` : "";
  const iframeSrc = `${vrUrl}?room=${encodeURIComponent(roomId)}&name=${encodeURIComponent(userName)}&role=${encodeURIComponent(userRole)}${serverParam}`;

  useEffect(() => {
    function handleMessage(event) {
      const data = event.data;
      if (!data || typeof data !== "object") return;

      switch (data.type) {
        case "ARISE_VR_MOOD_SELECTED":
          setActiveMood(data.mood);
          onMoodSelected(data.mood, data.affirmation);
          break;

        case "ARISE_VR_HAND_RAISE":
          onHandRaised(data.raised);
          break;

        case "ARISE_VR_EXIT":
          onExit();
          break;

        default:
          break;
      }
    }

    window.addEventListener("message", handleMessage);
    return () => window.removeEventListener("message", handleMessage);
  }, [onMoodSelected, onHandRaised, onExit]);

  return (
    <div style={{
      width: "100%",
      height: "720px",
      borderRadius: "16px",
      overflow: "hidden",
      boxShadow: "0 10px 30px rgba(0, 0, 0, 0.10)",
      border: "1px solid #E2E8F0",
      position: "relative",
      backgroundColor: "#FAF7F2"
    }}>
      <iframe
        src={iframeSrc}
        title="ARISE Care 3D Wellbeing Sanctuary"
        style={{ width: "100%", height: "100%", border: "none" }}
        allow="camera; microphone; xr-spatial-tracking; fullscreen"
      />
    </div>
  );
}
```

---

## 5. Usage in Your React Pages

In any page or modal in your React app:

```jsx
import React, { useState } from "react";
import AriseVRSpace from "./components/AriseVRSpace";

export default function SessionRoomPage() {
  const [currentMood, setCurrentMood] = useState(null);

  return (
    <div style={{ padding: "24px", maxWidth: "1280px", margin: "0 auto" }}>
      <h1>Student Session Room</h1>
      {currentMood && (
        <p style={{ color: "#2B5539", fontWeight: "600" }}>
          Current Selected Reflection: {currentMood}
        </p>
      )}

      {/* Embedded 3D Wellbeing Space */}
      <AriseVRSpace
        roomId="session_abc123"
        userName="Maya"
        userRole="Student"
        onMoodSelected={(mood, affirmation) => {
          console.log(`Student selected ${mood}: "${affirmation}"`);
          setCurrentMood(mood);
          // Optional: Save to your backend database via fetch/axios
        }}
        onExit={() => {
          window.location.href = "/student/dashboard";
        }}
      />
    </div>
  );
}
```

---

## 6. Permissions & VR Headset Compatibility

> [!IMPORTANT]
> The iframe attribute **`allow="microphone; xr-spatial-tracking; fullscreen"`** is required for:
> - **WebXR VR Immersion**: Meta Quest 2, Quest 3, Meta Quest Pro, Pico 4, and Apple Vision Pro users clicking **"🥽 Enter VR"** to access stereoscopic 6DOF mode.
> - **Microphone Access**: Spatial audio & push-to-talk transmission.
> - **Full Screen**: Entering borderless immersion.

---

## 7. Operational Services Reference

For local testing:
- **Web Client**: `http://localhost:8080` (or `http://localhost:3000/vr-space/index.html`)
- **Multiplayer Server**: `ws://localhost:8085` (`cd multiplayer-server && node server.js`)
- **Backend Mock Adapter**: `http://localhost:3001` (`cd backend-mock && node server.js`)

You can launch all services and side-by-side test clients at any time with:
```bat
e:\DevLogs\VRSPACE\launch-all.bat
```
