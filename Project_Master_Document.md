# Project Master Document: TikkyARPG

## 🛠 Project Meta-Data
**Engine**: Unity  
**Genre**: Party-Based ARPG / Base Management  
**Art Style**: 3D Cartoonish (Low-poly/Stylized)  
**Tone**: Light Fantasy with a focus on Comedy  
**Target Platform**: PC (Primary focus), Mobile-ready (Secondary)  

## 📐 Project Standards & Architecture

### Asset Management
**Root Directory**: All runtime-instantiated assets must live in the `Assets/` folder.

**Overworld Specifics**:
- **Tile Mesh**: `Assets/Overworld/Tile` (3D Cube).
- **Materials**: `Materials/Overworld/` (Indexed by Biome).

**Protocol**: Always verify new asset paths with the User to ensure compliance with project standards.

### Scripting Standards
**Root Directory**: `Scripts/`

**Protocol**: Always consult the User before creating new sub-folders or architecture to maintain clean organization.

## 🔄 Core Gameplay Loops

### 1. The Overworld (Strategic Map)
**Format**: Infinite, tile-based grid (3D Cubes on a 2D linear axis).

**Progression/Difficulty**:
- **North/South (Vertical)**: Tiers 1 (Village/Easy) through 20 (Extreme).
- **East/West (Horizontal)**: Difficulty remains constant within the same Tier.

**Biomes**: 
- Generated in "blocks" of tiles.
- **Constraint**: A biome must exist entirely within a single Tier.

**Interaction Logic**:
- **Hover**: Displays "Difficulty Tier" and "Biome Affix."
- **Selection**: Click to reveal a "Go" button.
- **Connection Rule**: A node can only be entered if a connected node has been cleared.
- **Fog of War**: A configurable parameter within the world generation script.

### 2. The Arenas (Tactical Combat)
**Perspective**: Top-down.  
**Control Scheme**: Indirect Party Control.  
**Movement**: Point-and-click to set party destination.  
**Active Player Skills**: Manual triggers for Dodge, Special Abilities, and Ultimates.  

### 3. The Village (Base Management)
**Interface**: Purely UI Menu-driven.  
**Purpose**: Upgrading the base, managing the party, and resource allocation.  

## 📝 Current Development Status
**Phase**: Initial Architecture & Overworld Logic.  
**Next Priority**: Establishing the World Generation logic (Tier math & Biome grouping).
