/**
 * AI Wellbeing NPC bots controller for web client
 */
class NPCManager {
  constructor(scene) {
    this.scene = scene;
    this.bots = [];
    this.interactiveObjects = [];

    this.botDefinitions = [
      {
        id: 'npc_aria',
        name: 'Aria',
        role: 'Welcome Guide',
        color: 0x61A6AB, // Soft Teal
        pos: { x: 0, y: 0, z: 4.8 },
        rot: Math.PI,
        dialogues: [
          "Welcome to ARISE Care! I'm Aria, your Welcome Guide.",
          "Use WASD keys to walk around and your mouse to look. In VR, look where you wish to go and move with your thumbstick.",
          "Feel free to sit on any circle chair, visit the Mood Garden, or watch the Breathing Orb in the center.",
          "Take this time entirely for yourself. You are in a safe, peaceful space."
        ]
      },
      {
        id: 'npc_milo',
        name: 'Milo',
        role: 'Mindfulness Companion',
        color: 0x7A9E84, // Sage Green
        pos: { x: 6.2, y: 0, z: 1.5 },
        rot: -Math.PI / 2,
        dialogues: [
          "Hello! I'm Milo. Whenever your thoughts feel busy, let's try a 5-4-3-2-1 grounding moment.",
          "Notice 5 colors around you: the warm wood, the soft sage leaves, and the golden lights.",
          "Feel 4 physical sensations: your feet on the ground, the air around you, and your hands resting.",
          "Take a slow breath in... and let it out gently. You're doing great."
        ]
      },
      {
        id: 'npc_alex',
        name: 'Alex',
        role: 'Peer Participant',
        color: 0x6B87A6, // Muted Blue
        pos: { x: 2.8, y: 0, z: 1.5 },
        rot: -Math.PI * 0.75,
        dialogues: [
          "Hey there! Exam prep was really stressing me out today, so I joined this circle to reset.",
          "I picked the 'Grounded' mood card earlier. Taking 10 minutes to breathe really shifts my perspective.",
          "It's really nice to have other students around in a calm space like this."
        ]
      },
      {
        id: 'npc_elena',
        name: 'Dr. Elena',
        role: 'Activity Facilitator',
        color: 0x8A6B8A, // Plum/Mauve
        pos: { x: -2.8, y: 0, z: 1.5 },
        rot: Math.PI * 0.75,
        dialogues: [
          "Welcome to our circle. I'm Dr. Elena, facilitating today's wellbeing check-in.",
          "Our shared intention today is gentle self-compassion and slowing our pace.",
          "When you are ready, gaze at the center Breathing Orb and synchronize your breath.",
          "Remember: anything you share here is voluntary, and you can step away whenever you need."
        ]
      }
    ];

    this.initNPCs();
  }

  initNPCs() {
    this.botDefinitions.forEach(def => {
      const botGroup = new THREE.Group();
      botGroup.position.set(def.pos.x, def.pos.y, def.pos.z);
      botGroup.rotation.y = def.rot;

      // Stylized Capsule Body
      const bodyGeom = new THREE.CylinderGeometry(0.28, 0.32, 1.1, 16);
      const bodyMat = new THREE.MeshStandardMaterial({
        color: def.color,
        roughness: 0.4,
        metalness: 0.1
      });
      const bodyMesh = new THREE.Mesh(bodyGeom, bodyMat);
      bodyMesh.position.y = 0.85;
      bodyMesh.castShadow = true;
      botGroup.add(bodyMesh);

      // Head Sphere
      const headGeom = new THREE.SphereGeometry(0.22, 16, 16);
      const headMat = new THREE.MeshStandardMaterial({
        color: 0xF2ECE1,
        roughness: 0.5
      });
      const headMesh = new THREE.Mesh(headGeom, headMat);
      headMesh.position.y = 1.6;
      headMesh.castShadow = true;
      botGroup.add(headMesh);

      // AI Badge Ring
      const ringGeom = new THREE.TorusGeometry(0.28, 0.02, 8, 24);
      const ringMat = new THREE.MeshBasicMaterial({ color: def.color });
      const ringMesh = new THREE.Mesh(ringGeom, ringMat);
      ringMesh.rotation.x = Math.PI / 2;
      ringMesh.position.y = 1.9;
      botGroup.add(ringMesh);

      botGroup.userData = {
        isNPC: true,
        id: def.id,
        name: def.name,
        role: def.role,
        dialogues: def.dialogues,
        dialogueIndex: 0,
        prompt: `Talk to ${def.name} (${def.role})`
      };

      this.scene.add(botGroup);
      this.bots.push(botGroup);
      this.interactiveObjects.push(bodyMesh);
      bodyMesh.userData = botGroup.userData;
    });
  }

  getInteractiveObjects() {
    return this.interactiveObjects;
  }

  triggerDialogue(botData) {
    const modal = document.getElementById('dialogue-modal');
    const speakerTag = document.getElementById('dialogue-speaker');
    const content = document.getElementById('dialogue-text');

    if (!modal || !content) return;

    speakerTag.innerText = `[AI Companion] ${botData.name} - ${botData.role}`;
    const text = botData.dialogues[botData.dialogueIndex % botData.dialogues.length];
    botData.dialogueIndex++;

    content.innerText = text;
    modal.style.display = 'block';

    if (this.dialogueTimeout) clearTimeout(this.dialogueTimeout);
    this.dialogueTimeout = setTimeout(() => {
      modal.style.display = 'none';
    }, 8000);
  }

  update(playerPos) {
    // Subtle idle breathing animation and turning towards player if close
    const time = Date.now() * 0.002;
    this.bots.forEach(bot => {
      bot.position.y = Math.sin(time + bot.position.x) * 0.02;

      // Turn towards player if within 3 meters
      if (playerPos) {
        const dist = bot.position.distanceTo(playerPos);
        if (dist < 3.2) {
          const targetRot = Math.atan2(playerPos.x - bot.position.x, playerPos.z - bot.position.z);
          bot.rotation.y = THREE.MathUtils.lerp(bot.rotation.y, targetRot, 0.04);
        }
      }
    });
  }
}
