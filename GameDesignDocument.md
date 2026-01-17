# ShootAndLoot - Game Design Document

## Overview
A first-person roguelike survival shooter inspired by MegaBonk. Players survive waves of enemies, collect XP to level up, choose random upgrades, and find weapon/item pickups that create synergistic builds.

## Core Gameplay Loop
1. **Survive** - Enemies spawn in waves with escalating difficulty
2. **Shoot** - Use weapons to defeat enemies (manual FPS aiming)
3. **Collect** - Gather XP gems dropped by defeated enemies
4. **Level Up** - Choose from random upgrade options when leveling
5. **Loot** - Find weapon upgrades and items throughout the arena
6. **Repeat** - Survive as long as possible (10-minute runs)

## Player Systems

### Movement
- WASD movement
- Mouse look (first-person camera)
- Sprint (Shift)
- Jump (Space)
- Optional: Slide/Dash ability (unlockable)

### Health
- Starting HP: 100
- Can be increased through upgrades
- Health pickups restore HP
- No natural regeneration (unless upgraded)

## Weapon System

### Starting Weapon
- Basic Pistol: Low damage, medium fire rate, unlimited ammo

### Weapon Types (Unlockable/Findable)
| Weapon | Damage | Fire Rate | Special |
|--------|--------|-----------|---------|
| Pistol | Low | Medium | Unlimited ammo |
| SMG | Low | High | Large magazine |
| Shotgun | High | Low | Spread shot |
| Rifle | High | Medium | Accurate |
| Rocket Launcher | Very High | Very Low | Explosion AoE |
| Laser | Medium | Continuous | Beam weapon |

### Weapon Upgrades
- Damage increase
- Fire rate increase
- Magazine size
- Reload speed
- Multishot
- Piercing rounds
- Explosive rounds
- Ricochet bullets
- Critical hit chance

## Enemy System

### Enemy Types
| Enemy | HP | Speed | Behavior |
|-------|-----|-------|----------|
| Walker | Low | Slow | Walks toward player |
| Runner | Low | Fast | Sprints at player |
| Tank | High | Very Slow | Absorbs damage |
| Shooter | Medium | Slow | Ranged attacks |
| Exploder | Low | Medium | Explodes on death |
| Boss | Very High | Varies | Special attacks |

### Wave System
- Waves every 30 seconds
- Each wave increases: enemy count, enemy HP, enemy variety
- Mini-boss every 2 minutes
- Final boss at 10 minutes

### XP Drops
- All enemies drop XP gems
- Larger enemies drop more XP
- XP is auto-collected within range (upgradeable)

## Progression Systems

### In-Run Progression (Resets each run)
- Level-up choices (pick 1 of 3 random upgrades)
- Weapon pickups
- Item pickups
- Stat increases

### Upgrade Categories
1. **Offensive** - Damage, crit, fire rate, multishot
2. **Defensive** - HP, armor, regen, shield
3. **Utility** - Speed, XP magnet range, pickup radius
4. **Special** - Unique abilities (dash, time slow, etc.)

### Meta-Progression (Persistent)
- Currency earned each run based on performance
- Permanent stat upgrades
- Unlock new starting weapons
- Unlock new characters/classes

## Items

### Passive Items (Stack/Synergize)
- Damage Amp - +10% damage (stacks)
- Speed Boots - +5% move speed (stacks)
- Magnet - +20% XP pickup range (stacks)
- Armor Plate - +10 max HP (stacks)
- Vampiric Fang - Heal on kill
- Lucky Coin - +5% crit chance

### Active Items (Cooldown-based)
- Health Pack - Restore 50 HP
- Speed Boost - 2x speed for 5 seconds
- Damage Boost - 2x damage for 5 seconds
- Shield - Invincibility for 3 seconds

## UI Requirements

### HUD
- Health bar (top-left)
- Current weapon + ammo (bottom-right)
- XP bar (bottom-center)
- Timer (top-center)
- Wave indicator
- Passive item icons (left side)

### Menus
- Main Menu (Play, Settings, Quit)
- Pause Menu
- Level-up selection screen (3 upgrade cards)
- Death screen (stats, retry, quit)
- Meta-progression shop

## Technical Architecture

### Scene Structure
- MainMenu (scene)
- Game (scene)
- UI managed via Canvas overlay

### Key Scripts
- PlayerController - Movement and camera
- WeaponManager - Weapon switching and firing
- Weapon - Base weapon class
- Enemy - Base enemy class
- EnemySpawner - Wave management
- XPSystem - Level and XP tracking
- UpgradeManager - Handle upgrade selection
- ItemManager - Track collected items
- GameManager - Game state and flow
- UIManager - HUD and menu updates

## Art Style (Placeholder)
- Use Unity primitives initially (cubes, capsules)
- Low-poly stylized aesthetic (future)
- Distinct enemy silhouettes
- Clear visual feedback for damage/pickups

## Audio (Placeholder)
- Weapon sounds
- Enemy sounds
- Pickup sounds
- Level-up fanfare
- Background music

## Development Phases

### Phase 1: Core Mechanics
- [x] Project setup
- [ ] FPS controller
- [ ] Basic weapon (pistol)
- [ ] Basic enemy (walker)
- [ ] Enemy spawning
- [ ] XP collection

### Phase 2: Progression
- [ ] Level-up system
- [ ] Upgrade selection UI
- [ ] Multiple upgrades
- [ ] Wave system

### Phase 3: Content
- [ ] Multiple weapons
- [ ] Multiple enemy types
- [ ] Item system
- [ ] Boss enemies

### Phase 4: Polish
- [ ] Meta-progression
- [ ] Sound effects
- [ ] Visual effects
- [ ] Balancing
