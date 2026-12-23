/**
 * Real-time Multiplayer Networking Controller for Web Client
 */
class MultiplayerClient {
  constructor(scene, options = {}) {
    this.scene = scene;
    this.serverUrl = options.serverUrl || `ws://${window.location.hostname || 'localhost'}:8085`;
    this.roomId = options.roomId || 'calm-room-01';
    this.userId = options.userId || `user_${Math.random().toString(36).substring(2, 8)}`;
    this.displayName = options.displayName || 'Student Guest';
    this.role = options.role || 'Student';
    this.theme = options.theme || 'SageGreen';

    this.ws = null;
    this.isConnected = false;
    this.isHost = false;
    this.selfId = null;

    // Remote Players Map: clientId -> { group, targetPos, targetYaw, nameplate, handBadge }
    this.remotePlayers = new Map();

    // Callbacks
    this.onRoomJoined = options.onRoomJoined || null;
    this.onChatMessage = options.onChatMessage || null;
    this.onPhaseChanged = options.onPhaseChanged || null;

    this.connect();
  }

  connect() {
    console.log(`[MultiplayerClient] Connecting to ${this.serverUrl}...`);
    try {
      this.ws = new WebSocket(this.serverUrl);

      this.ws.onopen = () => {
        this.isConnected = true;
        console.log('[MultiplayerClient] Connected to Multiplayer Server!');
        this.sendJoinRoom();
      };

      this.ws.onmessage = (event) => {
        try {
          const msg = JSON.parse(event.data);
          this.handleServerMessage(msg);
        } catch (err) {
          console.error('[MultiplayerClient] Parse error:', err);
        }
      };

      this.ws.onclose = () => {
        this.isConnected = false;
        console.warn('[MultiplayerClient] Disconnected from server. Operating in offline/local mode.');
        this.updateRosterUI();
      };

      this.ws.onerror = (err) => {
        console.warn('[MultiplayerClient] Connection failed. Fallback to local offline mode.');
      };
    } catch (e) {
      console.warn('[MultiplayerClient] WebSocket initialization error:', e);
    }
  }

  sendJoinRoom() {
    if (!this.isConnected) return;
    this.send({
      type: 'join_room',
      roomId: this.roomId,
      userId: this.userId,
      displayName: this.displayName,
      role: this.role,
      theme: this.theme
    });
  }

  send(data) {
    if (this.ws && this.ws.readyState === WebSocket.OPEN) {
      this.ws.send(JSON.stringify(data));
    }
  }

  handleServerMessage(msg) {
    switch (msg.type) {
      case 'joined_room':
        this.selfId = msg.selfId;
        this.role = msg.selfRole;
        this.isHost = msg.isHost;
        console.log(`[MultiplayerClient] Joined room ${msg.roomId} as ${this.displayName} (${this.role})`);

        // Spawn existing remote participants
        if (msg.participants) {
          msg.participants.forEach(p => {
            if (p.clientId !== this.selfId) {
              this.spawnRemoteAvatar(p);
            }
          });
        }

        if (this.onRoomJoined) this.onRoomJoined(msg);
        this.updateRosterUI();
        break;

      case 'player_joined':
        console.log(`[MultiplayerClient] Peer joined: ${msg.player.displayName}`);
        this.spawnRemoteAvatar(msg.player);
        this.updateRosterUI();
        break;

      case 'player_moved':
        this.updateRemotePlayerTransform(msg.clientId, msg.position, msg.rotation);
        break;

      case 'player_hand_raise':
        this.setRemotePlayerHandRaise(msg.clientId, msg.isHandRaised);
        break;

      case 'player_mute_status':
        this.setRemotePlayerMute(msg.clientId, msg.isMuted);
        break;

      case 'player_mood_selected':
        this.showPlayerMoodNotification(msg.displayName, msg.mood, msg.affirmation);
        break;

      case 'player_seated_status':
        this.setRemotePlayerSeated(msg.clientId, msg.isSeated, msg.position);
        break;

      case 'phase_changed':
        if (this.onPhaseChanged) this.onPhaseChanged(msg.newPhase, msg.breathingTechnique);
        break;

      case 'player_left':
        this.despawnRemoteAvatar(msg.clientId);
        this.updateRosterUI();
        break;

      case 'chat_broadcast':
        if (this.onChatMessage) this.onChatMessage(msg);
        break;

      case 'kicked':
        alert(`You were removed from the room: ${msg.reason}`);
        window.location.reload();
        break;

      case 'error':
        alert(`Multiplayer Notice: ${msg.message}`);
        break;
    }
  }

  spawnRemoteAvatar(p) {
    if (this.remotePlayers.has(p.clientId)) return;

    const group = new THREE.Group();
    group.position.set(p.position.x, p.position.y || 0, p.position.z);
    group.rotation.y = (p.rotation && p.rotation.yaw) ? p.rotation.yaw : 0;

    // Body Capsule
    const bodyGeom = new THREE.CylinderGeometry(0.28, 0.32, 1.1, 16);
    const bodyMat = new THREE.MeshStandardMaterial({
      color: p.role === 'Facilitator' ? 0x8A6B8A : 0x7A9E84,
      roughness: 0.4
    });
    const bodyMesh = new THREE.Mesh(bodyGeom, bodyMat);
    bodyMesh.position.y = 0.85;
    bodyMesh.castShadow = true;
    group.add(bodyMesh);

    // Head Sphere
    const headGeom = new THREE.SphereGeometry(0.24, 16, 16);
    const headMat = new THREE.MeshStandardMaterial({ color: 0xF2ECE1, roughness: 0.5 });
    const headMesh = new THREE.Mesh(headGeom, headMat);
    headMesh.position.y = 1.6;
    headMesh.castShadow = true;
    group.add(headMesh);

    // Hand-raise floating icon
    const handGeom = new THREE.SphereGeometry(0.12, 8, 8);
    const handMat = new THREE.MeshBasicMaterial({ color: 0xFFD700 });
    const handBadge = new THREE.Mesh(handGeom, handMat);
    handBadge.position.set(0.35, 1.85, 0);
    handBadge.visible = !!p.isHandRaised;
    group.add(handBadge);

    this.scene.add(group);

    this.remotePlayers.set(p.clientId, {
      group,
      targetPos: new THREE.Vector3(p.position.x, p.position.y || 0, p.position.z),
      targetYaw: group.rotation.y,
      handBadge,
      data: p
    });
  }

  updateRemotePlayerTransform(clientId, pos, rot) {
    const entry = this.remotePlayers.get(clientId);
    if (!entry) return;

    entry.targetPos.set(pos.x, pos.y || 0, pos.z);
    if (rot && rot.yaw !== undefined) {
      entry.targetYaw = rot.yaw;
    }
  }

  setRemotePlayerHandRaise(clientId, isRaised) {
    const entry = this.remotePlayers.get(clientId);
    if (!entry) return;
    entry.handBadge.visible = isRaised;
    entry.data.isHandRaised = isRaised;
    this.updateRosterUI();
  }

  setRemotePlayerMute(clientId, isMuted) {
    const entry = this.remotePlayers.get(clientId);
    if (!entry) return;
    entry.data.isMuted = isMuted;
    this.updateRosterUI();
  }

  setRemotePlayerSeated(clientId, isSeated, pos) {
    const entry = this.remotePlayers.get(clientId);
    if (!entry) return;
    entry.data.isSeated = isSeated;
    if (pos) {
      entry.targetPos.set(pos.x, pos.y, pos.z);
    }
  }

  despawnRemoteAvatar(clientId) {
    const entry = this.remotePlayers.get(clientId);
    if (!entry) return;
    this.scene.remove(entry.group);
    this.remotePlayers.delete(clientId);
  }

  sendLocalTransform(pos, yaw, pitch) {
    if (!this.isConnected) return;
    this.send({
      type: 'sync_transform',
      position: { x: pos.x, y: pos.y, z: pos.z },
      rotation: { yaw: yaw },
      headPitch: pitch
    });
  }

  sendToggleHandRaise() {
    this.send({ type: 'toggle_hand_raise' });
  }

  sendToggleMute(isMuted) {
    this.send({ type: 'toggle_mute', isMuted: isMuted });
  }

  sendSelectMood(mood, affirmation) {
    this.send({ type: 'select_mood', mood, affirmation });
  }

  sendSetSeated(isSeated, chairPos) {
    this.send({ type: 'set_seated', isSeated, chairPosition: chairPos });
  }

  sendChatMessage(text) {
    this.send({ type: 'chat_message', text });
  }

  updateRemoteInterpolation(delta) {
    this.remotePlayers.forEach(p => {
      p.group.position.lerp(p.targetPos, 0.15);
      p.group.rotation.y = THREE.MathUtils.lerp(p.group.rotation.y, p.targetYaw, 0.15);
    });
  }

  showPlayerMoodNotification(name, mood, affirmation) {
    console.log(`[Mood Shared] ${name} chose "${mood}": ${affirmation}`);
    const chatLog = document.getElementById('chat-log');
    if (chatLog) {
      const msgDiv = document.createElement('div');
      msgDiv.className = 'chat-msg';
      msgDiv.innerHTML = `<span class="chat-author" style="color:#61A6AB">${name}</span> shared mood <b>${mood}</b>: <i>"${affirmation}"</i>`;
      chatLog.appendChild(msgDiv);
      chatLog.scrollTop = chatLog.scrollHeight;
    }
  }

  updateRosterUI() {
    const rosterList = document.getElementById('roster-list');
    const rosterCount = document.getElementById('roster-count');
    if (!rosterList) return;

    rosterList.innerHTML = '';
    const totalCount = this.remotePlayers.size + 1;
    if (rosterCount) rosterCount.innerText = `(${totalCount}/8)`;

    // Local user
    const selfLi = document.createElement('li');
    selfLi.className = 'roster-item';
    selfLi.innerHTML = `<span><b>${this.displayName}</b> (You)</span> <span class="roster-role-badge ${this.role === 'Facilitator' ? 'fac' : ''}">${this.role}</span>`;
    rosterList.appendChild(selfLi);

    // Remote users
    this.remotePlayers.forEach(p => {
      const li = document.createElement('li');
      li.className = 'roster-item';
      const handIcon = p.data.isHandRaised ? '✋ ' : '';
      const muteIcon = p.data.isMuted ? ' 🔇' : '';
      li.innerHTML = `<span>${handIcon}${p.data.displayName}${muteIcon}</span> <span class="roster-role-badge ${p.data.role === 'Facilitator' ? 'fac' : ''}">${p.data.role}</span>`;
      rosterList.appendChild(li);
    });
  }
}
