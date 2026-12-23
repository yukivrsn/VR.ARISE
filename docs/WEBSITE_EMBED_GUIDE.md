# Website Embedding Guide

This guide explains how to embed the **ARISE Care VR** wellbeing sanctuary directly into the ARISE Care web platform (such as Next.js pages `/student/sessions/[id]` or `/therapist/sessions/[id]`).

---

## 1. Quick Iframe Embed

Add the following iframe snippet into your React / Next.js component:

```tsx
export function VirtualTherapySpace({ sessionId, studentName, role }) {
  return (
    <div className="relative w-full h-[720px] rounded-2xl overflow-hidden shadow-2xl border border-gray-200">
      <iframe
        id="arise-vr-frame"
        src={`/vr-client/index.html?room=${sessionId}&name=${encodeURIComponent(studentName)}&role=${role}`}
        className="w-full h-full border-0"
        allow="camera; microphone; xr-spatial-tracking; fullscreen"
      />
    </div>
  );
}
```

> **Note on Permissions**: The `allow="microphone; xr-spatial-tracking; fullscreen"` attribute is mandatory to allow voice chat, WebXR headset immersion, and full-screen view.

---

## 2. Bidirectional Event Bridge (postMessage)

The embedded VR space communicates in real time with the host web application.

### A. Host Web App -> VR Space (Initialization)
When the student or therapist enters the session, the parent portal can configure the virtual avatar:

```javascript
const vrFrame = document.getElementById('arise-vr-frame').contentWindow;

// Send session authorization
vrFrame.postMessage({
  type: 'INIT_ARISE_VR_SESSION',
  roomId: 'session_8921',
  userId: 'usr_maya_44',
  displayName: 'Maya Lin',
  role: 'Student', // or 'Facilitator' / 'Therapist'
  authToken: 'jwt_secure_ticket_here'
}, '*');
```

### B. VR Space -> Host Web App (Telemetry & Mood Logging)
Listen for events triggered by the student inside the 3D space:

```javascript
window.addEventListener('message', (event) => {
  const data = event.data;
  if (!data || typeof data !== 'object') return;

  switch (data.type) {
    case 'ARISE_VR_READY':
      console.log('3D Sanctuary is initialized and ready.');
      break;

    case 'ARISE_VR_MOOD_SELECTED':
      // Automatically record student's voluntary mood in the session notes!
      console.log(`Student selected mood ${data.mood}: "${data.affirmation}"`);
      saveMoodToDatabase(data.mood, data.affirmation);
      break;

    case 'ARISE_VR_HAND_RAISE':
      // Update portal UI roster
      updateParticipantHandStatus(data.raised);
      break;

    case 'ARISE_VR_EXIT':
      // User clicked immediate safety exit
      window.location.href = '/student/dashboard';
      break;
  }
});
```

---

## 3. WebXR Headset Direct Immersion

Students using a **Meta Quest 2, Quest 3, Meta Quest Pro, Pico 4, or Apple Vision Pro** can open the session URL in their headset's built-in browser (Oculus Browser / Safari). Clicking **"🥽 Enter VR"** switches into full stereoscopic VR immersion with tracked hand controllers and natural eye-level head movement.
No app installation or sideloading is required.

---

## 4. Live Verification Widget

Test the live embed widget by navigating to:
```
http://localhost:8080/embed-widget.html
```
It demonstrates the embedded frame, active mood telemetry, and safety exits.
