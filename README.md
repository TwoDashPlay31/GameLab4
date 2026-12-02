# Лабораторная работа №4 — Интерфейсы

Продолжение игры-кликера (ЛР2, с перезарядкой и сферами из ЛР3) и редактора противников (ЛР1).

Решение `GameLab2.slnx`:

| Проект | Что это |
|---|---|
| `GameData` | Общая библиотека: `ISaveList<T>`, абстрактный `CEnemyTemplate` и типы Normal / Armored / Healing, `EnemyTemplateConverter` (полиморфный JSON с полем `$type`), `JsonEnemySaver` |
| `EnemyEditor` | Задание 1: редактор противников разных типов, сохранение/загрузка через `ISaveList` |
| `GameLab2` | Задание 2: игра — `IEnemy`, абстрактный `CEnemy`, `CNormalEnemy` / `CArmoredEnemy` / `CHealingEnemy`, фабрика `EnemyFactory` (рефлексия), сохранение прогресса `PlayerSaver : ISaveList<Player>` |

Ветки: `enemy-types` (TwoDashPlay31), `enemy-editor` и `game-save-ui` (Geperi).
