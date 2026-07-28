# 🚀 Warlords v1.1.0 Beta

**A new version is here!** 🎉

This update introduces the first version of the loot and inventory system, making monster rewards more meaningful while laying the foundation for future equipment and item management.

---

# ✨ New Features

## 🎁 Item Drop System

Monsters can now drop items upon defeat.

Features include:

- Every monster now has **3 possible item drops**
- Players automatically receive **Gold** after defeating monsters
- Gold rewards are randomized based on monster rarity

```csharp
int finalGold = baseGold * GetGoldMultiplier(currentMonster.Rarity);
```

---

## 🎒 Inventory System (In Development)

The first version of the inventory system has been added.

Includes:

- Added a **Bag** button to the Dashboard
- Added a new **frmInventory** form
- Added **ucInventorySlot** for inventory slot management

---

# ⚖️ Adjustments

## 📜 Battle Reward Summary

The battle reward prompt has been reorganized for better readability.

Reward order:

- EXP
- Gold
- Item Drops

---

## 🗂️ Code Refactoring

The monster loot system has been separated from `clsMonsterStats`.

Changes include:

- Monster loot is now managed by a dedicated `clsMonsterDrop` class
- Improves code organization
- Makes future loot expansion easier to maintain

---

# 🚧 Ongoing Development

## 🎒 Inventory

The Inventory System is now available, but it is **not yet populated with items**. Additional functionality such as item storage, equipment, consumables, and item interactions will be added in upcoming updates.

---

Thank you for playing **Warlords!**

More features are coming soon, including equipment, consumable items, shops, crafting, quests, and additional monsters.
