# VR Hardware & WebXR Setup Guide

This guide covers setup and configuration for VR headsets across **Standalone WebXR** and **Unity OpenXR (PCVR/Standalone)**.

---

## 1. Supported Hardware & Runtimes

| Headset | Runtime | Mode | Notes |
| :--- | :--- | :--- | :--- |
| **Meta Quest 2, 3, Pro** | Oculus Browser / WebXR | Browser Direct | Zero install: open session link in Oculus Browser & click "Enter VR" |
| **Meta Quest (Link/AirLink)**| Oculus Link / SteamVR | PCVR Standalone | Supported via Unity 6 OpenXR or WebXR over Chrome/Edge |
| **Valve Index / HTC Vive** | SteamVR / OpenXR | PCVR | WebXR via Chrome or Unity Standalone Windows Player |
| **Pico 4 / Neo 3** | Pico Browser / WebXR | Browser Direct | WebXR supported out of the box |
| **Apple Vision Pro** | Safari (visionOS) | WebXR | Spatial tracking supported via Safari WebXR flags |

---

## 2. Browser WebXR Direct Mode (No Installation Needed)

1. Put on your VR headset.
2. Open the headset's built-in web browser (e.g. Meta Quest Browser).
3. Navigate to the session URL (e.g., `http://your-arise-domain:8080`).
4. Click the blue **"🥽 Enter VR"** button in the bottom toolbar.
5. Accept the browser's spatial tracking permission prompt.
6. You are immediately placed inside the 3D Virtual Calm Room with 6DOF head and controller tracking.

---

## 3. Unity OpenXR Standalone Configuration

For native build deployments:
1. Open Unity Editor (`6000.0.71f1` LTS).
2. Go to `Edit -> Project Settings -> XR Plug-in Management`.
3. Under the **Windows Standalone** and/or **Android** tabs, ensure **OpenXR** is checked.
4. Under `OpenXR Feature Groups`, enable:
   - *Meta Quest Support*
   - *Eye & Hand Interaction Profiles*
   - *XR Interaction Toolkit (v3.3.2)*
5. The `XRInputHandler` component on the player rig automatically binds to tracked controller pose and trigger inputs.
