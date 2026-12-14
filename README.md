# HLSL Shader Studies

A collection of real-time graphics shaders written in HLSL for MonoGame, built system by system. Each folder is a small runnable project focused on one technique, and the featured project implements a published algorithm from a technical paper.

## Featured project: Cellular Shading for Organic Topology

I chose a technical paper and implemented its algorithm as a shader. I chose Worley noise, the cellular texture basis function, and used it to shade organic surfaces. I wanted to model natural surfaces procedurally so I had to find an algorithm that would be a great fit. I had decided to choose coral as the organic surface.

What the shader does:

- Computes 3D Worley cellular noise in HLSL
- Searches the 27 neighboring lattice cells for the nearest feature point
- Layers fractal octaves of the noise for finer detail
- Displaces vertices along their normals, so the surface itself grows the organic, bumpy topology
- Shades each pixel from the same noise, with a coral tint that can be changed live
- Shows the result on an L-system coral, a table coral model, a sphere, and a plane
- Live controls adjust noise density, displacement amplitude, octaves, invert, and color

The L-system coral matters to the piece. Cellular shading on a flat plane looks like a texture. On branching organic geometry it reads as growth, which is what the project is about.

My full write-up of the project, including how to implement the shader step by step: [Cellular Shading for Organic Topology paper](https://docs.google.com/document/d/1wMt79KQnQviXN3k-13wKePqcz0BIPJif/edit?usp=sharing)

[![Cellular Shading demo](cellular-shading-demo.gif)](https://youtu.be/HZu5S9cZ9Pw)

[Watch the demo video](https://youtu.be/HZu5S9cZ9Pw)

The algorithm comes from Steven Worley's paper, [A Cellular Texture Basis Function](https://dl.acm.org/doi/pdf/10.1145/237170.237267) (SIGGRAPH 1996).

The project was also inspired by [The Book of Shaders, Chapter 12: Cellular Noise](https://thebookofshaders.com/12/), which is where I first saw cellular noise explained as a shading technique.

## Exercises and Studies

### Lighting

- `01-Textured-Triangle`: first shader, textured triangle with no lighting
- `02-Orbiting-Camera`: world, view, and projection transforms with an orbiting camera
- `03-Ambient-Diffuse-Lighting`: ambient plus Lambert diffuse on a bunny model
- `04-Gouraud-Phong-Toon-Lighting`: per-vertex, per-pixel, and toon banded lighting compared on one torus
- `Lighting-Models-Comparison`: six models side by side, Gouraud, Phong, Blinn-Phong, Schlick, Toon, and half-Lambert

### Environment and materials

- `05-Skybox`: cube-map skybox rendering
- `06-Environment-Reflection`: cube-map reflection blended with a decal texture on a helicopter
- `Reflection-Refraction-Fresnel`: reflection, refraction, chromatic dispersion, and Fresnel blending across several models and skyboxes
- `07-Normal-Mapping`: tangent-space normal mapping with Blinn specular
- `Bump-Mapping-Variants`: bump mapping, reflective and refractive variants, and normal visualization
- `08-Projective-Texture-Mapping`: projecting a texture from a light viewpoint

### Shadows, occlusion, and post-processing

- `09-Shadow-Mapping`: depth map rendered from the light, compared in the main pass
- `12-SSAO`: screen-space ambient occlusion with a depth and normal buffer and a 16-sample kernel
- `08a-Image-Processing`: full-screen post-processing, posterized grayscale

### Particles

- `10-Billboard-Particles`: camera-facing billboard fire particles that grow and fade with age
- `Particle-Fountain-Physics`: CPU particle fountain with gravity, wind, bounce, friction, and emitter shapes

### Shared library

- `SimpleEngine`: shared skybox and CPU particle system used by several projects

## Building

Requires Visual Studio 2022 and the .NET 6 SDK on Windows. Open the solution file, set any project as the startup project, and run. MonoGame 3.8.1 restores from NuGet. Most projects let you cycle techniques, models, or skyboxes with the keyboard, with on-screen text showing the current settings.

## Tech

C# · HLSL · MonoGame 3.8.1 · .NET 6

## Credits

All shader and application code is mine. Some demo assets, including skybox images, the bunny and teapot models, and a few textures, belong to their original creators and are included so the projects run.
