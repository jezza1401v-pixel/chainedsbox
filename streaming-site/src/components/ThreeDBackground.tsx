"use client";

import { useRef, useMemo } from 'react';
import { Canvas, useFrame } from '@react-three/fiber';
import { Icosahedron, ScrollControls, useScroll, Float } from '@react-three/drei';
import * as THREE from 'three';

function Particles({ count = 50 }) {
  const mesh = useRef<THREE.InstancedMesh>(null);
  const scroll = useScroll();

  const dummy = useMemo(() => new THREE.Object3D(), []);

  const particles = useMemo(() => {
    const temp = [];
    for (let i = 0; i < count; i++) {
      const x = (Math.random() - 0.5) * 20;
      const y = (Math.random() - 0.5) * 20;
      const z = (Math.random() - 0.5) * 10 - 5;
      const scale = Math.random() * 0.5 + 0.1;
      const rotX = Math.random() * Math.PI;
      const rotY = Math.random() * Math.PI;
      const rotZ = Math.random() * Math.PI;
      const speed = Math.random() * 0.2 + 0.1;
      temp.push({ x, y, z, scale, rotX, rotY, rotZ, speed });
    }
    return temp;
  }, [count]);

  useFrame((state) => {
    if (!mesh.current) return;

    // Make particles react to scroll
    const scrollOffset = scroll ? scroll.offset : 0;

    particles.forEach((particle, i) => {
      let { x, y, z, scale, rotX, rotY, rotZ, speed } = particle;

      // Add floating motion + scroll reactivity
      const t = state.clock.elapsedTime * speed;

      // Calculate y position based on scroll, moving upwards as you scroll down
      const currentY = y + (scrollOffset * 15) + Math.sin(t) * 0.5;

      // Wrap particles around so they loop seamlessly
      let wrappedY = currentY;
      if (wrappedY > 10) wrappedY = wrappedY - 20;
      if (wrappedY < -10) wrappedY = wrappedY + 20;

      dummy.position.set(x, wrappedY, z);
      dummy.rotation.set(rotX + t, rotY + t, rotZ);
      dummy.scale.set(scale, scale, scale);
      dummy.updateMatrix();
      mesh.current!.setMatrixAt(i, dummy.matrix);
    });
    mesh.current.instanceMatrix.needsUpdate = true;
  });

  return (
    <instancedMesh ref={mesh} args={[undefined, undefined, count]}>
      <icosahedronGeometry args={[1, 0]} />
      <meshStandardMaterial
        color="#9146FF"
        wireframe={true}
        transparent
        opacity={0.6}
        emissive="#772CE8"
        emissiveIntensity={0.5}
      />
    </instancedMesh>
  );
}

function Scene() {
  return (
    <>
      <ambientLight intensity={0.2} />
      <directionalLight position={[10, 10, 5]} intensity={1} color="#A970FF" />
      <pointLight position={[-10, -10, -5]} intensity={0.5} color="#0E0E10" />

      <ScrollControls pages={3} damping={0.1}>
        <Float speed={1.5} rotationIntensity={1} floatIntensity={2}>
            {/* Main large center object */}
            <Icosahedron args={[2, 0]} position={[0, 0, -2]}>
              <meshStandardMaterial color="#0E0E10" wireframe={true} />
            </Icosahedron>
        </Float>
        <Particles count={100} />
      </ScrollControls>
    </>
  );
}

export default function ThreeDBackground() {
  return (
    <div className="fixed inset-0 z-[-1] bg-[#0E0E10]">
      <Canvas camera={{ position: [0, 0, 8], fov: 50 }}>
        <Scene />
      </Canvas>
    </div>
  );
}
