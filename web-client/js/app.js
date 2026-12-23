/**
 * ARISE Care VR - Main Application Controller
 */

// Global State
let scene, camera, renderer, clock;
let environment, breathingOrb, npcManager, multiplayer;
let moveForward = false, moveBackward = false, moveLeft = false, moveRight = false;
let isPointerLocked = false;
let euler = new THREE.Euler(0, 0, 0, 'YXZ');
let hoveredInteractable = null;
let isSeated = false;
let isMuted = false;
let isHandRaised = false;

// URL Query Params or Defaults
const urlParams = new URLSearchParams(window.location.search);
const userConfig = {
  roomId: urlParams.get('room') || 'calm-room-01',
  userId: urlParams.get('user') || `usr_${Math.random().toString(36).substring(2, 7)}`,
  displayName: urlParams.get('name') || 'Student Guest',
  role: urlParams.get('role') || 'Student',
  serverUrl: urlParams.get('server') || null
};

function init() {
  const container = document.getElementById('canvas-container');

  // 1. Scene & Clock
  scene = new THREE.Scene();
  scene.background = new THREE.Color(0xFAF7F2); // Warm calm cream
  scene.fog = new THREE.FogExp2(0xFAF7F2, 0.025);
  clock = new THREE.Clock();

  // 2. Camera
  camera = new THREE.PerspectiveCamera(65, window.innerWidth / window.innerHeight, 0.1, 100);
  camera.position.set(0, 1.6, 5.5); // Standing eye height in calm room entrance

  // 3. Renderer with Soft Shadows & WebXR Support
  renderer = new THREE.WebGLRenderer({ antialias: true, powerPreference: 'high-performance' });
  renderer.setSize(window.innerWidth, window.innerHeight);
  renderer.setPixelRatio(Math.min(window.devicePixelRatio, 2));
  renderer.shadowMap.enabled = true;
  renderer.shadowMap.type = THREE.PCFSoftShadowMap;
  renderer.xr.enabled = true; // Enables WebXR VR Headset Mode!
  container.appendChild(renderer.domElement);

  // 4. Soft Natural Lighting
  setupLighting();

  // 5. Environment & Interactive Systems
  environment = new EnvironmentBuilder(scene);
  breathingOrb = new BreathingOrb(scene);
  npcManager = new NPCManager(scene);

  // 6. Real Multiplayer Client
  multiplayer = new MultiplayerClient(scene, {
    serverUrl: userConfig.serverUrl,
    roomId: userConfig.roomId,
    userId: userConfig.userId,
    displayName: userConfig.displayName,
    role: userConfig.role,
    onChatMessage: handleIncomingChat,
    onPhaseChanged: handlePhaseChanged
  });

  // 7. Input & Event Listeners
  setupDesktopControls();
  setupHUDControls();
  setupWebBridge();
  window.addEventListener('resize', onWindowResize);

  // Start Animation Loop (supports WebXR VR and standard desktop)
  renderer.setAnimationLoop(animate);

  console.log('[ARISE Care VR] 3D World successfully loaded.');
}

function setupLighting() {
  // Hemispheric Ambient (Soft sky blue to warm cream ground)
  const hemiLight = new THREE.HemisphereLight(0xE8F4F8, 0xFAF7F2, 0.75);
  hemiLight.position.set(0, 20, 0);
  scene.add(hemiLight);

  // Warm Directional Sunlight
  const dirLight = new THREE.DirectionalLight(0xFFF4E6, 1.1);
  dirLight.position.set(12, 18, 10);
  dirLight.castShadow = true;
  dirLight.shadow.mapSize.width = 2048;
  dirLight.shadow.mapSize.height = 2048;
  dirLight.shadow.camera.near = 0.5;
  dirLight.shadow.camera.far = 45;
  dirLight.shadow.camera.left = -18;
  dirLight.shadow.camera.right = 18;
  dirLight.shadow.camera.top = 18;
  dirLight.shadow.camera.bottom = -18;
  scene.add(dirLight);
}

function setupDesktopControls() {
  const canvas = renderer.domElement;

  canvas.addEventListener('click', () => {
    if (!isPointerLocked && !renderer.xr.isPresenting) {
      canvas.requestPointerLock();
    } else {
      interactWithHovered();
    }
  });

  document.addEventListener('pointerlockchange', () => {
    isPointerLocked = (document.pointerLockElement === canvas);
    const hint = document.getElementById('instructions-hint');
    if (hint) {
      hint.innerText = isPointerLocked ? "WASD to move | E to interact | Esc to unlock mouse" : "Click anywhere in the 3D space to look around";
    }
  });

  document.addEventListener('mousemove', (e) => {
    if (!isPointerLocked) return;
    const movementX = e.movementX || 0;
    const movementY = e.movementY || 0;

    euler.setFromQuaternion(camera.quaternion);
    euler.y -= movementX * 0.0022;
    euler.x -= movementY * 0.0022;
    euler.x = Math.max(-Math.PI / 2.3, Math.min(Math.PI / 2.3, euler.x));
    camera.quaternion.setFromEuler(euler);
  });

  document.addEventListener('keydown', (e) => {
    switch (e.code) {
      case 'KeyW': moveForward = true; break;
      case 'KeyS': moveBackward = true; break;
      case 'KeyA': moveLeft = true; break;
      case 'KeyD': moveRight = true; break;
      case 'KeyE': interactWithHovered(); break;
      case 'KeyH': toggleHandRaise(); break;
      case 'KeyM': toggleMute(); break;
      case 'Escape':
        if (isSeated) standUpFromChair();
        break;
    }
  });

  document.addEventListener('keyup', (e) => {
    switch (e.code) {
      case 'KeyW': moveForward = false; break;
      case 'KeyS': moveBackward = false; break;
      case 'KeyA': moveLeft = false; break;
      case 'KeyD': moveRight = false; break;
    }
  });
}

function updateMovement(delta) {
  if (isSeated) return; // Seated users remain fixed on their chair

  const moveSpeed = 3.2 * delta;
  const forward = new THREE.Vector3(0, 0, -1).applyQuaternion(camera.quaternion);
  forward.y = 0;
  forward.normalize();

  const side = new THREE.Vector3(1, 0, 0).applyQuaternion(camera.quaternion);
  side.y = 0;
  side.normalize();

  if (moveForward) camera.position.addScaledVector(forward, moveSpeed);
  if (moveBackward) camera.position.addScaledVector(forward, -moveSpeed);
  if (moveRight) camera.position.addScaledVector(side, moveSpeed);
  if (moveLeft) camera.position.addScaledVector(side, -moveSpeed);

  // Keep camera on terrace boundary
  const distFromCenter = Math.sqrt(camera.position.x * camera.position.x + camera.position.z * camera.position.z);
  if (distFromCenter > 14.5) {
    camera.position.x = (camera.position.x / distFromCenter) * 14.5;
    camera.position.z = (camera.position.z / distFromCenter) * 14.5;
  }
}

function checkRaycastInteraction() {
  const raycaster = new THREE.Raycaster();
  raycaster.setFromCamera(new THREE.Vector2(0, 0), camera);

  const targets = [
    ...environment.getInteractiveObjects(),
    ...npcManager.getInteractiveObjects()
  ];

  const intersects = raycaster.intersectObjects(targets, true);
  const promptEl = document.getElementById('interaction-prompt');

  if (intersects.length > 0 && intersects[0].distance < 3.8) {
    const hitObj = intersects[0].object;
    hoveredInteractable = hitObj.userData;

    if (promptEl && hoveredInteractable && hoveredInteractable.prompt) {
      promptEl.innerText = `[E / Click] ${hoveredInteractable.prompt}`;
      promptEl.style.display = 'block';
    }
  } else {
    hoveredInteractable = null;
    if (promptEl) promptEl.style.display = 'none';
  }
}

function interactWithHovered() {
  if (!hoveredInteractable) return;

  if (hoveredInteractable.isNPC) {
    npcManager.triggerDialogue(hoveredInteractable);
  } else if (hoveredInteractable.isChair) {
    sitInChair(hoveredInteractable);
  } else if (hoveredInteractable.isMoodCard) {
    selectMoodCard(hoveredInteractable);
  }
}

function sitInChair(chairData) {
  isSeated = true;
  camera.position.set(chairData.sitPos.x, 1.15, chairData.sitPos.z);
  multiplayer.sendSetSeated(true, chairData.sitPos);

  const promptEl = document.getElementById('interaction-prompt');
  if (promptEl) {
    promptEl.innerText = "Seated in circle. Press [Escape] or move to stand up.";
    promptEl.style.display = 'block';
  }
}

function standUpFromChair() {
  if (!isSeated) return;
  isSeated = false;
  camera.position.y = 1.6;
  camera.position.add(new THREE.Vector3(0, 0, 0.6).applyQuaternion(camera.quaternion));
  multiplayer.sendSetSeated(false);
}

function selectMoodCard(cardData) {
  multiplayer.sendSelectMood(cardData.mood, cardData.affirmation);

  // Show immediate local feedback
  const modal = document.getElementById('dialogue-modal');
  const speakerTag = document.getElementById('dialogue-speaker');
  const content = document.getElementById('dialogue-text');
  if (modal && content) {
    speakerTag.innerText = `Mood Card Selected: ${cardData.mood}`;
    content.innerText = `"${cardData.affirmation}"\n\nYour reflection is voluntary and shared with the circle.`;
    modal.style.display = 'block';
  }

  // Notify parent website
  if (window.parent && window.parent !== window) {
    window.parent.postMessage({
      type: 'ARISE_VR_MOOD_SELECTED',
      mood: cardData.mood,
      affirmation: cardData.affirmation
    }, '*');
  }
}

function setupHUDControls() {
  // Hand Raise Button
  const btnHand = document.getElementById('btn-hand');
  if (btnHand) btnHand.addEventListener('click', toggleHandRaise);

  // Mute Button
  const btnMute = document.getElementById('btn-mute');
  if (btnMute) btnMute.addEventListener('click', toggleMute);

  // Breathing Pattern Toggle
  const btnBreathing = document.getElementById('btn-breathing');
  if (btnBreathing) {
    const patterns = ['BoxBreathing4444', 'Calming478', 'GentleDeep'];
    let idx = 0;
    btnBreathing.addEventListener('click', () => {
      idx = (idx + 1) % patterns.length;
      const nextPat = patterns[idx];
      breathingOrb.setPattern(nextPat);
      btnBreathing.innerText = `🌬️ Pattern: ${nextPat.replace('Breathing4444', ' Box').replace('GentleDeep', ' Deep')}`;
    });
  }

  // Leave Room Immediate Safety Button
  const btnLeave = document.getElementById('btn-leave');
  if (btnLeave) {
    btnLeave.addEventListener('click', () => {
      if (confirm('Leave virtual wellbeing room and return to dashboard?')) {
        if (window.parent && window.parent !== window) {
          window.parent.postMessage({ type: 'ARISE_VR_EXIT' }, '*');
        }
        window.location.href = '/student/dashboard';
      }
    });
  }

  // WebXR Enter VR Button
  const btnVR = document.getElementById('btn-vr');
  if (btnVR) {
    if ('xr' in navigator) {
      navigator.xr.isSessionSupported('immersive-vr').then(supported => {
        if (supported) {
          btnVR.style.display = 'flex';
          btnVR.addEventListener('click', toggleWebXRSession);
        } else {
          btnVR.title = "No VR headset detected on this browser (Desktop mode active)";
        }
      });
    }
  }

  // Chat send button
  const chatInput = document.getElementById('chat-input');
  const chatSend = document.getElementById('chat-send');
  if (chatSend && chatInput) {
    const sendMsg = () => {
      const text = chatInput.value.trim();
      if (!text) return;
      multiplayer.sendChatMessage(text);
      chatInput.value = '';
    };
    chatSend.addEventListener('click', sendMsg);
    chatInput.addEventListener('keydown', (e) => {
      if (e.key === 'Enter') sendMsg();
    });
  }
}

function toggleHandRaise() {
  isHandRaised = !isHandRaised;
  const btn = document.getElementById('btn-hand');
  if (btn) {
    btn.classList.toggle('active', isHandRaised);
    btn.innerText = isHandRaised ? '✋ Lower Hand' : '✋ Raise Hand';
  }
  multiplayer.sendToggleHandRaise();

  // Notify parent website
  if (window.parent && window.parent !== window) {
    window.parent.postMessage({ type: 'ARISE_VR_HAND_RAISE', raised: isHandRaised }, '*');
  }
}

function toggleMute() {
  isMuted = !isMuted;
  const btn = document.getElementById('btn-mute');
  if (btn) {
    btn.classList.toggle('active', isMuted);
    btn.innerText = isMuted ? '🔇 Unmute' : '🎙️ Mute';
  }
  multiplayer.sendToggleMute(isMuted);
}

function toggleWebXRSession() {
  if (!navigator.xr) return;
  if (renderer.xr.isPresenting) {
    renderer.xr.getSession().end();
  } else {
    navigator.xr.requestSession('immersive-vr', {
      optionalFeatures: ['local-floor', 'bounded-floor', 'hand-tracking']
    }).then(session => {
      renderer.xr.setSession(session);
      console.log('[WebXR] Immersive VR Session Started!');
    }).catch(err => {
      alert(`VR Launch error: ${err.message}`);
    });
  }
}

function setupWebBridge() {
  window.addEventListener('message', (event) => {
    const data = event.data;
    if (!data || typeof data !== 'object') return;

    if (data.type === 'INIT_ARISE_VR_SESSION') {
      console.log('[WebBridge] Parent window injected session data:', data);
      if (data.displayName) userConfig.displayName = data.displayName;
      if (data.role) userConfig.role = data.role;
      if (data.roomId) userConfig.roomId = data.roomId;
    }
  });

  // Announce ready to parent window
  if (window.parent && window.parent !== window) {
    window.parent.postMessage({ type: 'ARISE_VR_READY' }, '*');
  }
}

function handleIncomingChat(msg) {
  const chatLog = document.getElementById('chat-log');
  if (!chatLog) return;
  const div = document.createElement('div');
  div.className = 'chat-msg';
  div.innerHTML = `<span class="chat-author">${msg.senderName}:</span> ${msg.message}`;
  chatLog.appendChild(div);
  chatLog.scrollTop = chatLog.scrollHeight;
}

function handlePhaseChanged(newPhase, technique) {
  console.log(`[Session Phase Changed] ${newPhase}`);
  if (technique) breathingOrb.setPattern(technique);

  const phaseTag = document.getElementById('room-phase-tag');
  if (phaseTag) phaseTag.innerText = newPhase;
}

function onWindowResize() {
  camera.aspect = window.innerWidth / window.innerHeight;
  camera.updateProjectionMatrix();
  renderer.setSize(window.innerWidth, window.innerHeight);
}

function animate() {
  const delta = clock.getDelta();

  updateMovement(delta);
  checkRaycastInteraction();

  breathingOrb.update();
  npcManager.update(camera.position);

  // Sync transform to other multiplayer clients (every ~50ms)
  if (multiplayer && (moveForward || moveBackward || moveLeft || moveRight)) {
    euler.setFromQuaternion(camera.quaternion);
    multiplayer.sendLocalTransform(camera.position, euler.y, euler.x);
  }

  // Smooth interpolation for remote avatars
  if (multiplayer) {
    multiplayer.updateRemoteInterpolation(delta);
  }

  renderer.render(scene, camera);
}

// Initialize on DOM Ready
window.addEventListener('DOMContentLoaded', init);
