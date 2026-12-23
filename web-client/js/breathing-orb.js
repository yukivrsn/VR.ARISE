/**
 * ARISE Care Breathing Orb Controller
 * Procedurally animated 3D breathing sphere with synchronized UI
 */
class BreathingOrb {
  constructor(scene) {
    this.scene = scene;
    this.currentPattern = 'BoxBreathing4444'; // 'BoxBreathing4444', 'Calming478', 'GentleDeep'
    this.startTime = Date.now();
    this.minScale = 0.7;
    this.maxScale = 1.6;

    this.colors = {
      inhale: new THREE.Color(0x7A9E84), // Sage Green
      holdFull: new THREE.Color(0xD4AF37), // Warm Gold
      exhale: new THREE.Color(0x61A6AB), // Soft Teal
      holdEmpty: new THREE.Color(0x8A84A3) // Lavender
    };

    this.init3D();
  }

  init3D() {
    const orbGroup = new THREE.Group();
    orbGroup.position.set(0, 1.6, 0);

    // Inner glowing sphere
    const geom = new THREE.SphereGeometry(0.55, 32, 32);
    this.mat = new THREE.MeshStandardMaterial({
      color: this.colors.inhale,
      roughness: 0.2,
      metalness: 0.1,
      transparent: true,
      opacity: 0.9,
      emissive: this.colors.inhale,
      emissiveIntensity: 0.3
    });
    this.mesh = new THREE.Mesh(geom, this.mat);
    this.mesh.castShadow = true;
    orbGroup.add(this.mesh);

    // Outer translucent aura
    const auraGeom = new THREE.SphereGeometry(0.68, 24, 24);
    this.auraMat = new THREE.MeshBasicMaterial({
      color: this.colors.inhale,
      transparent: true,
      opacity: 0.25,
      wireframe: true
    });
    this.auraMesh = new THREE.Mesh(auraGeom, this.auraMat);
    orbGroup.add(this.auraMesh);

    // Ambient Point Light emanating from Orb
    this.light = new THREE.PointLight(0x7A9E84, 1.2, 8);
    this.light.position.set(0, 0, 0);
    orbGroup.add(this.light);

    this.group = orbGroup;
    this.scene.add(this.group);
  }

  setPattern(pattern) {
    this.currentPattern = pattern;
    this.startTime = Date.now();
  }

  getTimings() {
    switch (this.currentPattern) {
      case 'Calming478':
        return { inhale: 4, holdFull: 7, exhale: 8, holdEmpty: 0 };
      case 'GentleDeep':
        return { inhale: 5, holdFull: 0, exhale: 5, holdEmpty: 0 };
      case 'BoxBreathing4444':
      default:
        return { inhale: 4, holdFull: 4, exhale: 4, holdEmpty: 4 };
    }
  }

  update(timeSeconds) {
    const timings = this.getTimings();
    const totalCycle = timings.inhale + timings.holdFull + timings.exhale + timings.holdEmpty;
    const elapsed = (Date.now() - this.startTime) / 1000;
    const t = elapsed % totalCycle;

    let scale = this.minScale;
    let targetColor = this.colors.inhale;
    let phaseName = 'Inhale';
    let phaseSecondsRemaining = 0;
    let progressPercent = 0;

    if (t < timings.inhale) {
      phaseName = 'Inhale Slowly...';
      const p = t / timings.inhale;
      const eased = 0.5 - 0.5 * Math.cos(p * Math.PI);
      scale = THREE.MathUtils.lerp(this.minScale, this.maxScale, eased);
      targetColor = this.colors.inhale;
      phaseSecondsRemaining = Math.ceil(timings.inhale - t);
      progressPercent = p * 100;
    } else if (t < timings.inhale + timings.holdFull) {
      phaseName = 'Hold Full...';
      scale = this.maxScale;
      targetColor = this.colors.holdFull;
      const holdT = t - timings.inhale;
      phaseSecondsRemaining = Math.ceil(timings.holdFull - holdT);
      progressPercent = (holdT / timings.holdFull) * 100;
    } else if (t < timings.inhale + timings.holdFull + timings.exhale) {
      phaseName = 'Exhale Gently...';
      const exhaleT = t - (timings.inhale + timings.holdFull);
      const p = exhaleT / timings.exhale;
      const eased = 0.5 - 0.5 * Math.cos(p * Math.PI);
      scale = THREE.MathUtils.lerp(this.maxScale, this.minScale, eased);
      targetColor = this.colors.exhale;
      phaseSecondsRemaining = Math.ceil(timings.exhale - exhaleT);
      progressPercent = p * 100;
    } else {
      phaseName = 'Rest...';
      scale = this.minScale;
      targetColor = this.colors.holdEmpty;
      const emptyT = t - (timings.inhale + timings.holdFull + timings.exhale);
      phaseSecondsRemaining = Math.ceil(timings.holdEmpty - emptyT);
      progressPercent = (emptyT / timings.holdEmpty) * 100;
    }

    // Apply scale & colors to 3D meshes
    this.mesh.scale.set(scale, scale, scale);
    this.auraMesh.scale.set(scale * 1.15, scale * 1.15, scale * 1.15);
    this.auraMesh.rotation.y += 0.005;
    this.auraMesh.rotation.x += 0.003;

    this.mat.color.lerp(targetColor, 0.08);
    this.mat.emissive.lerp(targetColor, 0.08);
    this.auraMat.color.lerp(targetColor, 0.08);
    this.light.color.lerp(targetColor, 0.08);

    // Update 2D Widget
    const phaseLabel = document.getElementById('phase-label');
    const timerBar = document.getElementById('timer-bar');
    if (phaseLabel) {
      phaseLabel.innerText = `${phaseName} (${phaseSecondsRemaining}s)`;
    }
    if (timerBar) {
      timerBar.style.width = `${progressPercent}%`;
      timerBar.style.backgroundColor = `#${targetColor.getHexString()}`;
    }
  }
}
