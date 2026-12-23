const http = require('http');
const { WebSocketServer, WebSocket } = require('ws');

const PORT = process.env.PORT || 8085;
const MAX_PARTICIPANTS_PER_ROOM = 8;

// In-Memory Room Database
// roomId -> { id, hostId, locked, currentPhase, breathingTechnique, breathingStartTime, participants: Map(), npcs: [] }
const rooms = new Map();

const server = http.createServer((req, res) => {
  // CORS Headers
  res.setHeader('Access-Control-Allow-Origin', '*');
  res.setHeader('Access-Control-Allow-Methods', 'GET, OPTIONS');
  res.setHeader('Access-Control-Allow-Headers', 'Content-Type');

  if (req.url === '/health') {
    res.writeHead(200, { 'Content-Type': 'application/json' });
    res.end(JSON.stringify({
      status: 'healthy',
      roomsCount: rooms.size,
      activeClients: Array.from(rooms.values()).reduce((sum, r) => sum + r.participants.size, 0),
      timestamp: Date.now()
    }));
    return;
  }

  res.writeHead(200, { 'Content-Type': 'text/plain' });
  res.end('ARISE Care VR Multiplayer Server is running.');
});

const wss = new WebSocketServer({ server });

function getOrCreateRoom(roomId) {
  if (!rooms.has(roomId)) {
    rooms.set(roomId, {
      id: roomId,
      hostId: null,
      locked: false,
      currentPhase: 'CircleGathering',
      breathingTechnique: 'BoxBreathing4444',
      breathingStartTime: Date.now(),
      participants: new Map(),
      npcs: initializeDefaultNPCs(roomId)
    });
    console.log(`[RoomManager] Created new room: ${roomId}`);
  }
  return rooms.get(roomId);
}

function initializeDefaultNPCs(roomId) {
  return [
    {
      id: `npc_aria_${roomId}`,
      name: 'Aria',
      role: 'WelcomeGuide',
      position: { x: 0, y: 0, z: 3.2 },
      rotation: { yaw: 180 },
      isBot: true,
      currentDialogue: 'Welcome to ARISE Care! Find a seat or explore the breathing garden.'
    },
    {
      id: `npc_milo_${roomId}`,
      name: 'Milo',
      role: 'WellbeingCompanion',
      position: { x: 5.2, y: 0, z: 1.0 },
      rotation: { yaw: -90 },
      isBot: true,
      currentDialogue: 'Take a gentle breath with me whenever you need.'
    },
    {
      id: `npc_alex_${roomId}`,
      name: 'Alex',
      role: 'PeerParticipant',
      position: { x: 2.8, y: 0, z: 1.5 },
      rotation: { yaw: -135 },
      isBot: true,
      currentDialogue: 'Glad to be here with you all today.'
    },
    {
      id: `npc_elena_${roomId}`,
      name: 'Dr. Elena',
      role: 'ActivityFacilitator',
      position: { x: 0, y: 0, z: 4.2 },
      rotation: { yaw: 180 },
      isBot: true,
      currentDialogue: 'Let us begin by taking a deep breath together.'
    }
  ];
}

function broadcastToRoom(room, message, excludeClientId = null) {
  const payload = JSON.stringify(message);
  for (const [clientId, participant] of room.participants.entries()) {
    if (clientId === excludeClientId) continue;
    if (participant.ws && participant.ws.readyState === WebSocket.OPEN) {
      participant.ws.send(payload);
    }
  }
}

wss.on('connection', (ws) => {
  let currentRoomId = null;
  let clientId = null;

  ws.on('message', (data) => {
    try {
      const msg = JSON.parse(data.toString());
      handleMessage(ws, msg);
    } catch (err) {
      console.error('[Multiplayer] Failed to parse message:', err);
    }
  });

  ws.on('close', () => {
    if (currentRoomId && clientId) {
      const room = rooms.get(currentRoomId);
      if (room && room.participants.has(clientId)) {
        const leavingUser = room.participants.get(clientId);
        room.participants.delete(clientId);
        console.log(`[Multiplayer] Client ${leavingUser.displayName} (${clientId}) left room ${currentRoomId}`);

        broadcastToRoom(room, {
          type: 'player_left',
          clientId: clientId,
          remainingCount: room.participants.size
        });

        if (room.participants.size === 0) {
          rooms.delete(currentRoomId);
          console.log(`[Multiplayer] Room ${currentRoomId} destroyed (empty)`);
        }
      }
    }
  });

  function handleMessage(ws, msg) {
    switch (msg.type) {
      case 'join_room': {
        const roomId = msg.roomId || 'calm-room-01';
        const room = getOrCreateRoom(roomId);

        if (room.locked) {
          ws.send(JSON.stringify({ type: 'error', message: 'This room has been locked by the facilitator.' }));
          return;
        }

        if (room.participants.size >= MAX_PARTICIPANTS_PER_ROOM) {
          ws.send(JSON.stringify({ type: 'error', message: 'Room capacity reached (8 max participants).' }));
          return;
        }

        clientId = msg.userId || `user_${Math.random().toString(36).substring(2, 9)}`;
        currentRoomId = roomId;

        // Authoritative Role assignment:
        // Student, Therapist, Facilitator
        let role = msg.role || 'Student';
        if (role === 'Facilitator' && room.hostId && room.hostId !== clientId && !msg.joinTicket?.startsWith('fac_')) {
          console.warn(`[Multiplayer] Downgraded unverified facilitator token for ${msg.displayName}`);
          role = 'Student';
        }
        if (!room.hostId) {
          room.hostId = clientId;
          if (role !== 'Therapist') role = 'Facilitator';
        }

        const newParticipant = {
          clientId,
          displayName: msg.displayName || 'Student Guest',
          role: role,
          theme: msg.theme || 'SageGreen',
          position: msg.position || calculateSpawnPosition(room.participants.size),
          rotation: msg.rotation || { yaw: 180 },
          headPitch: 0,
          leftHand: null,
          rightHand: null,
          isHandRaised: false,
          isMuted: false,
          isSeated: false,
          activeMood: null,
          ws
        };

        room.participants.set(clientId, newParticipant);

        // Send Join Success to joining client with full room snapshot
        const participantsSnapshot = Array.from(room.participants.values()).map(p => ({
          clientId: p.clientId,
          displayName: p.displayName,
          role: p.role,
          theme: p.theme,
          position: p.position,
          rotation: p.rotation,
          isHandRaised: p.isHandRaised,
          isMuted: p.isMuted,
          isSeated: p.isSeated,
          activeMood: p.activeMood
        }));

        ws.send(JSON.stringify({
          type: 'joined_room',
          roomId: room.id,
          selfId: clientId,
          selfRole: role,
          isHost: room.hostId === clientId,
          roomState: {
            currentPhase: room.currentPhase,
            breathingTechnique: room.breathingTechnique,
            breathingElapsed: (Date.now() - room.breathingStartTime) / 1000,
            locked: room.locked
          },
          participants: participantsSnapshot,
          npcs: room.npcs
        }));

        // Broadcast new player to all others
        broadcastToRoom(room, {
          type: 'player_joined',
          player: {
            clientId: newParticipant.clientId,
            displayName: newParticipant.displayName,
            role: newParticipant.role,
            theme: newParticipant.theme,
            position: newParticipant.position,
            rotation: newParticipant.rotation,
            isHandRaised: newParticipant.isHandRaised,
            isMuted: newParticipant.isMuted,
            isSeated: newParticipant.isSeated
          }
        }, clientId);

        console.log(`[Multiplayer] Client joined: ${newParticipant.displayName} [${role}] in ${roomId}`);
        break;
      }

      case 'sync_transform': {
        const room = rooms.get(currentRoomId);
        if (!room) return;
        const participant = room.participants.get(clientId);
        if (!participant) return;

        participant.position = msg.position;
        participant.rotation = msg.rotation;
        participant.headPitch = msg.headPitch || 0;
        participant.leftHand = msg.leftHand || null;
        participant.rightHand = msg.rightHand || null;

        // Relay to room peers
        broadcastToRoom(room, {
          type: 'player_moved',
          clientId: clientId,
          position: participant.position,
          rotation: participant.rotation,
          headPitch: participant.headPitch,
          leftHand: participant.leftHand,
          rightHand: participant.rightHand
        }, clientId);
        break;
      }

      case 'toggle_hand_raise': {
        const room = rooms.get(currentRoomId);
        if (!room) return;
        const participant = room.participants.get(clientId);
        if (!participant) return;

        participant.isHandRaised = !participant.isHandRaised;
        broadcastToRoom(room, {
          type: 'player_hand_raise',
          clientId: clientId,
          isHandRaised: participant.isHandRaised
        });
        break;
      }

      case 'toggle_mute': {
        const room = rooms.get(currentRoomId);
        if (!room) return;
        const participant = room.participants.get(clientId);
        if (!participant) return;

        participant.isMuted = msg.isMuted !== undefined ? msg.isMuted : !participant.isMuted;
        broadcastToRoom(room, {
          type: 'player_mute_status',
          clientId: clientId,
          isMuted: participant.isMuted
        });
        break;
      }

      case 'select_mood': {
        const room = rooms.get(currentRoomId);
        if (!room) return;
        const participant = room.participants.get(clientId);
        if (!participant) return;

        participant.activeMood = msg.mood;
        broadcastToRoom(room, {
          type: 'player_mood_selected',
          clientId: clientId,
          displayName: participant.displayName,
          mood: msg.mood,
          affirmation: msg.affirmation
        });
        break;
      }

      case 'set_seated': {
        const room = rooms.get(currentRoomId);
        if (!room) return;
        const participant = room.participants.get(clientId);
        if (!participant) return;

        participant.isSeated = !!msg.isSeated;
        if (msg.chairPosition) participant.position = msg.chairPosition;

        broadcastToRoom(room, {
          type: 'player_seated_status',
          clientId: clientId,
          isSeated: participant.isSeated,
          position: participant.position
        });
        break;
      }

      case 'facilitator_set_phase': {
        const room = rooms.get(currentRoomId);
        if (!room) return;
        const sender = room.participants.get(clientId);
        if (!sender || (sender.role !== 'Facilitator' && sender.role !== 'Therapist')) {
          ws.send(JSON.stringify({ type: 'error', message: 'Unauthorized: Facilitator role required.' }));
          return;
        }

        room.currentPhase = msg.newPhase;
        if (msg.newPhase === 'BreathingExercise') {
          room.breathingStartTime = Date.now();
        }

        broadcastToRoom(room, {
          type: 'phase_changed',
          newPhase: room.currentPhase,
          breathingTechnique: room.breathingTechnique
        });
        console.log(`[Multiplayer] Phase updated to ${msg.newPhase} by ${sender.displayName}`);
        break;
      }

      case 'facilitator_set_breathing': {
        const room = rooms.get(currentRoomId);
        if (!room) return;
        room.breathingTechnique = msg.technique;
        room.breathingStartTime = Date.now();

        broadcastToRoom(room, {
          type: 'breathing_pattern_changed',
          technique: room.breathingTechnique
        });
        break;
      }

      case 'facilitator_kick': {
        const room = rooms.get(currentRoomId);
        if (!room) return;
        const sender = room.participants.get(clientId);
        if (!sender || sender.role !== 'Facilitator') return;

        const target = room.participants.get(msg.targetClientId);
        if (target && target.ws) {
          target.ws.send(JSON.stringify({ type: 'kicked', reason: 'Removed by session facilitator.' }));
          target.ws.close();
        }
        break;
      }

      case 'chat_message': {
        const room = rooms.get(currentRoomId);
        if (!room) return;
        const sender = room.participants.get(clientId);
        if (!sender) return;

        broadcastToRoom(room, {
          type: 'chat_broadcast',
          senderId: clientId,
          senderName: sender.displayName,
          senderRole: sender.role,
          message: msg.text,
          timestamp: Date.now()
        });
        break;
      }
    }
  }
});

function calculateSpawnPosition(index) {
  const radius = 3.2;
  const angle = (index * 45) * (Math.PI / 180);
  return {
    x: Math.sin(angle) * radius,
    y: 0,
    z: Math.cos(angle) * radius
  };
}

server.listen(PORT, () => {
  console.log(`=======================================================`);
  console.log(`ARISE Care VR Multiplayer Server listening on port ${PORT}`);
  console.log(`WebSocket URL: ws://localhost:${PORT}`);
  console.log(`HTTP Health:   http://localhost:${PORT}/health`);
  console.log(`Capacity:      ${MAX_PARTICIPANTS_PER_ROOM} participants per room`);
  console.log(`=======================================================`);
});
