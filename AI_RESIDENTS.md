# Talking residents

The customers at the Cottage, Pizzeria and Post Office are played by an AI that runs on your own computer.
It is free, needs no key, and works offline once it is downloaded.

## Setup (once per computer)
1. Install Ollama from https://ollama.com/download (about 2 GB).
2. In a terminal, run `ollama pull qwen3.5:4b` (about 3.3 GB).
3. Start the game. Ollama has to be running in the background.

Without it the game still works, but the residents only say a few prewritten lines.

## Changing things
- Characters: edit the profiles in `Assets/Residents` in the Inspector.
- Model and reply length: `Assets/Residents/LocalAI`.
- `Tools > Unfit Express > Place Residents` puts the residents back in the scene. Run `Build UI` after it.
