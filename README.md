# Simple Path Tracer

A simple path tracer written in C#.

## Features

Very little.  Traces a single path per sample.  No point lights or direct lighting logic, so images are quite grainy but
do smooth over many iterations.  

### Geometry

* Spheres

### BRDFs

* Lambertian

## AI Usage

I'm writing this for the fun of coding, and to improve my Neovim set up, so not using AI in the core logic; however AI is
used to write the unit tests (prior to writing the corresponding code).  Also, I am cribbing some sections of logic from
various previous ray tracers I've written, some of which did use more AI, so there is a chance some has ended up in here
indirectly.
