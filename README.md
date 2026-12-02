# Sticky Rice Survivor

เกมยิงมุมมองจากด้านบน (2D top-down shooter) ทำด้วย Unity เป้าหมายคือเอาชีวิตรอดจากสไลม์และค้างคาวที่เข้ามาจากรอบทิศ และทำคะแนนให้ได้มากที่สุด ยิ่งเล่นนาน ศัตรูยิ่งออกมาถี่ขึ้น

## วิธีเล่น

| ปุ่ม | ทำอะไร |
|---|---|
| WASD หรือลูกศร | เดิน |
| เมาส์ | เล็ง |
| คลิกซ้ายค้าง | ยิง |
| R | เล่นใหม่เมื่อ Game Over |
| Esc | ออกจากเกม (เวอร์ชัน Windows) |

## OOP ที่ใช้ในเกม

| เรื่อง | ไฟล์ | ใช้ทำอะไร |
|---|---|---|
| Encapsulation | `Health.cs` | `CurrentHp` เป็น `private set` คลาสอื่นอ่านได้แต่แก้เองไม่ได้ ต้องลดเลือดผ่าน `TakeDamage()` |
| Abstract Class, Inheritance, Polymorphism | `Enemy.cs`, `Slime.cs`, `Bat.cs`, `BigSlime.cs` | ศัตรูทุกตัวสืบทอดจาก `Enemy` แล้ว override `Move()` ของตัวเอง ส่วน `BigSlime` override `Die()` ให้แตกเป็นสไลม์เล็ก 2 ตัว |
| Interface | `IDamageable.cs`, `Bullet.cs` | `Player`, `Enemy` และ `Crate` ใช้ `IDamageable` กระสุนจึงเรียก `TakeDamage()` ได้โดยไม่ต้องรู้ว่าโดนอะไร |
| Event | `Health.cs`, `Enemy.cs`, `GameUI.cs` | `GameUI` ฟัง `OnHealthChanged`, `OnDied` และ `OnAnyEnemyKilled` เพื่ออัปเดตเลือด คะแนน และหน้า Game Over |

## ไฟล์ในโปรเจกต์

- `Assets/Scripts/` โค้ดเกม 11 ไฟล์
- `Assets/Editor/GameBuilder.cs` สร้างฉาก Prefab UI และไฟล์เกม Windows จากเมนู **Sticky Rice Survivor > Build Everything**
- `Tools/make_sprites.py` สร้างภาพพิกเซลชั่วคราวที่เกมใช้อยู่ตอนนี้

## เปิดโปรเจกต์

ใช้ Unity 6000.3.19f1 เปิดผ่าน Unity Hub (Add project from disk) แล้วเปิดฉาก `Assets/Scenes/Main.unity`
