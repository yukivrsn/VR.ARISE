/**
 * Procedural 3D Environment Builder for ARISE Care Web Client
 */
class EnvironmentBuilder {
  constructor(scene) {
    this.scene = scene;
    this.interactiveObjects = [];
    this.chairs = [];
    this.moodCards = [];

    this.materials = {
      wood: new THREE.MeshStandardMaterial({ color: 0x9E7850, roughness: 0.6 }),
      stone: new THREE.MeshStandardMaterial({ color: 0xE2DFD8, roughness: 0.8 }),
      cushionSage: new THREE.MeshStandardMaterial({ color: 0x7A9E84, roughness: 0.7 }),
      cushionTeal: new THREE.MeshStandardMaterial({ color: 0x61A6AB, roughness: 0.7 }),
      water: new THREE.MeshStandardMaterial({
        color: 0x489FB5,
        roughness: 0.1,
        metalness: 0.1,
        transparent: true,
        opacity: 0.75
      }),
      foliage: new THREE.MeshStandardMaterial({ color: 0x5B8A62, roughness: 0.85 }),
      whiteboard: new THREE.MeshStandardMaterial({ color: 0xFDFDFD, roughness: 0.3 })
    };

    this.build();
  }

  build() {
    this.buildFoundation();
    this.buildPavilion();
    this.buildTherapyCircle();
    this.buildCentralPlanter();
    this.buildMoodGarden();
    this.buildPond();
    this.buildBotanicalTrees();
    this.buildSessionBoard();
  }

  buildFoundation() {
    // Large circular stone terrace
    const floorGeom = new THREE.CylinderGeometry(16, 16, 0.4, 48);
    const floor = new THREE.Mesh(floorGeom, this.materials.stone);
    floor.position.y = -0.2;
    floor.receiveShadow = true;
    this.scene.add(floor);

    // Outer grass ring
    const grassGeom = new THREE.RingGeometry(15.8, 35, 48);
    const grassMat = new THREE.MeshStandardMaterial({ color: 0x6E8E68, roughness: 0.9 });
    const grass = new THREE.Mesh(grassGeom, grassMat);
    grass.rotation.x = -Math.PI / 2;
    grass.position.y = -0.05;
    grass.receiveShadow = true;
    this.scene.add(grass);
  }

  buildPavilion() {
    const pavilionGroup = new THREE.Group();
    const pillarCount = 8;
    const radius = 6.8;

    for (let i = 0; i < pillarCount; i++) {
      const angle = (i * 2 * Math.PI) / pillarCount;
      const x = Math.sin(angle) * radius;
      const z = Math.cos(angle) * radius;

      // Wooden Pillar
      const pillarGeom = new THREE.CylinderGeometry(0.18, 0.22, 4.2, 16);
      const pillar = new THREE.Mesh(pillarGeom, this.materials.wood);
      pillar.position.set(x, 2.1, z);
      pillar.castShadow = true;
      pillar.receiveShadow = true;
      pavilionGroup.add(pillar);
    }

    // Domed Ring Beam
    const ringGeom = new THREE.TorusGeometry(radius + 0.1, 0.16, 12, 48);
    const ring = new THREE.Mesh(ringGeom, this.materials.wood);
    ring.rotation.x = Math.PI / 2;
    ring.position.y = 4.2;
    pavilionGroup.add(ring);

    this.scene.add(pavilionGroup);
  }

  buildTherapyCircle() {
    const chairCount = 8;
    const radius = 3.4;

    for (let i = 0; i < chairCount; i++) {
      const angle = (i * 2 * Math.PI) / chairCount;
      const x = Math.sin(angle) * radius;
      const z = Math.cos(angle) * radius;

      const chairGroup = new THREE.Group();
      chairGroup.position.set(x, 0, z);
      chairGroup.rotation.y = angle + Math.PI; // Face the center

      // Seat Cushion
      const cushionGeom = new THREE.BoxGeometry(0.7, 0.18, 0.65);
      const cushion = new THREE.Mesh(cushionGeom, this.materials.cushionSage);
      cushion.position.y = 0.38;
      cushion.castShadow = true;
      chairGroup.add(cushion);

      // Ergonomic Backrest
      const backrestGeom = new THREE.BoxGeometry(0.68, 0.55, 0.12);
      const backrest = new THREE.Mesh(backrestGeom, this.materials.cushionSage);
      backrest.position.set(0, 0.72, -0.28);
      backrest.castShadow = true;
      chairGroup.add(backrest);

      // Wood Base Pedestal
      const baseGeom = new THREE.CylinderGeometry(0.28, 0.34, 0.3, 16);
      const base = new THREE.Mesh(baseGeom, this.materials.wood);
      base.position.y = 0.15;
      chairGroup.add(base);

      chairGroup.userData = {
        isChair: true,
        chairIndex: i,
        sitPos: { x: x, y: 0.45, z: z },
        prompt: `Sit in Therapy Circle (Chair ${i + 1})`
      };

      cushion.userData = chairGroup.userData;
      this.interactiveObjects.push(cushion);
      this.chairs.push(chairGroup);
      this.scene.add(chairGroup);
    }
  }

  buildCentralPlanter() {
    // Raised stone planter underneath the breathing orb
    const planterGeom = new THREE.CylinderGeometry(1.6, 1.8, 0.35, 32);
    const planter = new THREE.Mesh(planterGeom, this.materials.stone);
    planter.position.set(0, 0.15, 0);
    planter.receiveShadow = true;
    this.scene.add(planter);

    // Soil
    const soilGeom = new THREE.CylinderGeometry(1.4, 1.4, 0.05, 32);
    const soilMat = new THREE.MeshStandardMaterial({ color: 0x4A3728, roughness: 0.9 });
    const soil = new THREE.Mesh(soilGeom, soilMat);
    soil.position.set(0, 0.33, 0);
    this.scene.add(soil);
  }

  buildMoodGarden() {
    const gardenGroup = new THREE.Group();
    gardenGroup.position.set(9.2, 0, 1.5);

    // Wooden Display Table
    const tableGeom = new THREE.BoxGeometry(3.2, 0.85, 1.1);
    const table = new THREE.Mesh(tableGeom, this.materials.wood);
    table.position.y = 0.42;
    table.castShadow = true;
    table.receiveShadow = true;
    gardenGroup.add(table);

    // 4 Interactive Mood Cards
    const cards = [
      { mood: 'Peaceful', color: 0x7A9E84, x: -1.1, affirmation: "I am present and breathing at my own pace." },
      { mood: 'Grounded', color: 0x61A6AB, x: -0.37, affirmation: "I am centered, supported, and safe right here." },
      { mood: 'Reflective', color: 0x8A84A3, x: 0.37, affirmation: "I honor my feelings without self-judgment." },
      { mood: 'Hopeful', color: 0xD4AF37, x: 1.1, affirmation: "Each gentle breath is a new beginning." }
    ];

    cards.forEach(c => {
      const cardGeom = new THREE.BoxGeometry(0.5, 0.04, 0.65);
      const cardMat = new THREE.MeshStandardMaterial({
        color: c.color,
        roughness: 0.3,
        metalness: 0.1
      });
      const card = new THREE.Mesh(cardGeom, cardMat);
      card.position.set(c.x, 0.88, 0);
      card.rotation.x = 0.25;
      card.castShadow = true;

      card.userData = {
        isMoodCard: true,
        mood: c.mood,
        affirmation: c.affirmation,
        prompt: `Select '${c.mood}' Mood Card`
      };

      gardenGroup.add(card);
      this.interactiveObjects.push(card);
      this.moodCards.push(card);
    });

    this.scene.add(gardenGroup);
  }

  buildPond() {
    const pondGroup = new THREE.Group();
    pondGroup.position.set(0, 0, -10.5);

    // Water basin
    const waterGeom = new THREE.CylinderGeometry(4.2, 4.4, 0.1, 32);
    const water = new THREE.Mesh(waterGeom, this.materials.water);
    water.position.y = 0.04;
    pondGroup.add(water);

    // 5 Stepping Stones
    for (let i = -2; i <= 2; i++) {
      const stoneGeom = new THREE.CylinderGeometry(0.42, 0.48, 0.12, 16);
      const stone = new THREE.Mesh(stoneGeom, this.materials.stone);
      stone.position.set(i * 1.1, 0.08, Math.sin(i) * 0.4);
      stone.castShadow = true;
      pondGroup.add(stone);
    }

    this.scene.add(pondGroup);
  }

  buildBotanicalTrees() {
    const treeGroup = new THREE.Group();
    const angles = [0.5, 1.2, 2.3, 3.4, 4.2, 5.1];

    angles.forEach((angle, idx) => {
      const r = 12.8;
      const x = Math.sin(angle) * r;
      const z = Math.cos(angle) * r;

      const singleTree = new THREE.Group();
      singleTree.position.set(x, 0, z);

      // Trunk
      const trunkGeom = new THREE.CylinderGeometry(0.25, 0.35, 2.8, 12);
      const trunk = new THREE.Mesh(trunkGeom, this.materials.wood);
      trunk.position.y = 1.4;
      trunk.castShadow = true;
      singleTree.add(trunk);

      // Foliage Clusters
      const canopyGeom = new THREE.SphereGeometry(1.6, 16, 16);
      const canopy = new THREE.Mesh(canopyGeom, this.materials.foliage);
      canopy.position.y = 3.2;
      canopy.scale.set(1.1, 0.9, 1.1);
      canopy.castShadow = true;
      singleTree.add(canopy);

      treeGroup.add(singleTree);
    });

    this.scene.add(treeGroup);
  }

  buildSessionBoard() {
    const boardGroup = new THREE.Group();
    boardGroup.position.set(-7.2, 0, 0);
    boardGroup.rotation.y = Math.PI / 2;

    // Posts
    const postGeom = new THREE.CylinderGeometry(0.1, 0.1, 3.2, 12);
    const postL = new THREE.Mesh(postGeom, this.materials.wood);
    postL.position.set(-1.4, 1.6, 0);
    const postR = new THREE.Mesh(postGeom, this.materials.wood);
    postR.position.set(1.4, 1.6, 0);
    boardGroup.add(postL, postR);

    // Board Panel
    const panelGeom = new THREE.BoxGeometry(3.0, 1.7, 0.1);
    const panel = new THREE.Mesh(panelGeom, this.materials.whiteboard);
    panel.position.set(0, 2.0, 0);
    panel.castShadow = true;
    boardGroup.add(panel);

    this.scene.add(boardGroup);
  }

  getInteractiveObjects() {
    return this.interactiveObjects;
  }
}
