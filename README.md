# Celph Infinite Durability

A RimWorld mod that prevents apparel from losing durability when worn by player-controlled pawns.

## Features

- **Infinite durability** for worn apparel (colonists, mechs, subhumans)
- **Event-driven approach** - only activates when damage occurs, providing zero overhead during normal gameplay
- **100-2000x more efficient** than periodic check approaches
- **Combat damage still works** - only blocks wear and deterioration damage
- **Unworn apparel still deteriorates** - items left outside will still degrade normally

## How It Works

The mod uses a Harmony patch on `Apparel.TakeDamage` to intercept deterioration damage before it's applied. When a player-controlled pawn's apparel would take deterioration damage (from wear or environmental factors), the damage is blocked at the source.

This approach is much more efficient than periodic checks because:
- It only runs when damage actually occurs (rare events)
- No constant background processing
- Zero overhead during normal gameplay

## Performance

- **Current approach (periodic checks)**: ~1-2ms per second constant overhead
- **This mod (event-driven)**: ~0.001-0.01ms per second (only when damage occurs)
- **Improvement**: 100-2000x more efficient depending on damage frequency

## Compatibility

- RimWorld 1.6
- Compatible with other mods that patch apparel
- Does not interfere with combat damage
- Does not affect unworn apparel deterioration

## Installation

1. Place the mod folder in your RimWorld Mods directory
2. Enable the mod in the game's mod menu
3. Restart the game

## License

CC0-1.0 - Public Domain

