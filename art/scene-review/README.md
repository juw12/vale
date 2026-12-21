# Lumen · Lumenshard

![Three.js preview](preview.jpg)

Original Blender source and a self-contained glTF 2.0 binary for review. The editor shard placer loads the FBX child and fits its visual bounds to the old trigger. The sphere is still a fallback if the asset is unavailable. Existing placed objects are not migrated.

- [Lumen.blend](Lumen.blend) — editable in Blender 5.3.1. Z up.
- [Lumen.glb](Lumen.glb) — Three.js, Y up, 686 triangles. No sidecar textures.
- Host reference: `index.html` on 8bda3abd.

Centred in the existing 0.4-unit placeholder envelope. Visual asset only, leave the quest collider, pickup and count with the host.

Verified by reopening the source and loading the export with Three.js GLTFLoader r160 offline.
The image is from that loader, not an app screenshot. No deployment or in-app performance claim.

Re-export as FBX from Blender (meshes only, Y up, -Z forward); inspect import and pickup in Unity before release.
