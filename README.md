<div align="center">

# 🧪 PharmacyPlus

**A 3D first-person dystopian apothecary game where you craft remedies tailored to incoming customers' requests.**

![Engine](https://img.shields.io/badge/Godot-4%20(.NET)-478CBF?style=for-the-badge&logo=godot-engine&logoColor=white)
![Language](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=csharp&logoColor=white)
![Status](https://img.shields.io/badge/Status-Work%20in%20Progress-yellow?style=for-the-badge)
![Platform](https://img.shields.io/badge/Platform-Windows-lightgrey?style=for-the-badge)

</div>

---

## 📖 About the Game

**PharmacyPlus** is a 3D first-person simulation game built in **Godot 4 (C#)** and set in a dystopian world. Working behind the counter of a makeshift pharmacy, you gather raw ingredients, process them across different crafting stations, and prepare custom remedies to meet the specific demands of incoming customers.

> *Note: This repository is an active gameplay prototype focused on core first-person interaction, inventory architecture, and workstation mechanics.*

---

## ✨ Core Mechanics
<img width="800" height="450" alt="RadialMenuDemo" src="https://github.com/user-attachments/assets/c60e893d-14cf-4512-b0f5-db4c0f1fefcc" />

* **🎡 Radial Inventory & Quick-Equip System** — Hold the inventory key to open an 8-slot octagonal radial menu without breaking first-person immersion. Instead of a standard OS cursor, a virtual direction vector tracks relative mouse movement (`InputEventMouseMotion`) to snap selection onto each slice, equipping the chosen item's 3D model directly into the player's hand socket.
* **🏗️ Decoupled Data & UI Architecture** — Built on custom `Resource` classes (`Inventory`, `InvSlot`, `InvItem`) separated from the UI layer (`RadialMenu`, `InvUISlot`) using C# `event Action` observers for automatic slot synchronization and item stacking.
* **🤝 Modular World Interaction** — Raycast-based interaction system driven by a shared `IInteractable` interface with dynamic shader outlines for workstations and world objects.

---

## 🎮 Controls

| Action | Key | Description |
| :--- | :---: | :--- |
| **Move** | `W` `A` `S` `D` | Walk around the shop |
| **Jump** | `Space` | Jump |
| **Look** | `Mouse` | First-person camera control |
| **Interact** | `E` | Use workstations (Mixer, Extraction, Counter, Bed) |
| **Radial Inventory** | `Hold` Inventory Key + `Mouse` | Open the radial wheel, aim at a slot, and release to equip |

---

## 🛠️ Running from Source

1. Install **Godot 4 (.NET / C# Edition)** and the **.NET SDK**.
2. Clone this repository:
   ```bash
   git clone https://github.com/Buraka12/PharmacyPlus.git
   ```
3. Open **Godot Engine**, click **Import**, and select `project.godot` inside the cloned folder.
4. Click the **Build** button in the top-right corner to compile the C# solution, then press **F5** to run.

---

## 📁 Project Structure

```text
PharmacyPlus/
├── assets/          # 3D models (.glb), textures, and UI sprites
├── resources/       # Scriptable Resource files (Inventory & InvItem data)
├── scenes/          # Player, levels, workstations, items, and UI scenes
├── shaders/         # Custom outline and screen transition shaders
├── scripts/
│   ├── core/        # GameManager and IInteractable interface
│   ├── inventory/   # Resource data layer and RadialMenu UI logic
│   ├── player/      # First-person controller, raycast interaction, and hand socket
│   └── world/       # Workstation interaction scripts
└── project.godot
```

---

## 🙌 Credits

* **Programming (All Code):** [Burak Taşcı](https://github.com/Buraka12)
* **3D Modeling & Environment Assets:** [Metehan-07](https://github.com/Metehan-07)
* **Test Item Assets:** [kenney.nl](https://kenney.nl/)
