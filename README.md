# Sticky Rice Survivor

เกมยิงมุมมองจากด้านบน (2D top-down shooter) ทำด้วย Unity ในโลกขนมไทย ผู้เล่นเป็นข้าวเหนียวมะม่วง ยิงทองหยอดสู้กับขนมชั้นและช่อม่วงที่บุกเข้ามาจากรอบทิศ เป้าหมายคือเอาชีวิตรอดและทำคะแนนให้ได้มากที่สุด ยิ่งเล่นนาน ศัตรูยิ่งออกมาถี่ขึ้น

## วิธีเล่น

| ปุ่ม | ทำอะไร |
|---|---|
| WASD หรือลูกศร | เดิน |
| เมาส์ | เล็ง |
| คลิกซ้ายค้าง | ยิง |
| R | เล่นใหม่เมื่อ Game Over |
| Esc | ออกจากเกม (เวอร์ชัน Windows) |

## ตัวละคร

| คลาส | ขนม | ทำอะไร |
|---|---|---|
| `StickyRice` | ข้าวเหนียวมะม่วง | ผู้เล่น เดินและยิง |
| `KhanomChan` | ขนมชั้น | ศัตรู เดินตรงเข้าหา |
| `ChorMuang` | ช่อม่วง | ศัตรู บินซิกแซก |
| `BigKhanomChan` | ขนมชั้นก้อนใหญ่ | ศัตรู เด้งเป็นจังหวะ ตายแล้วแตกเป็นขนมชั้นชิ้นเล็ก 2 ชิ้น |
| `MoKaeng` | ขนมหม้อแกง | ของกีดขวาง ยิง 3 นัดแตก |
| `ThongYot` | ทองหยอด | กระสุน |

## OOP ที่ใช้ในเกม

| เรื่อง | ไฟล์ | ใช้ทำอะไร |
|---|---|---|
| Encapsulation | `Health.cs` | `CurrentHp` เป็น `private set` คลาสอื่นอ่านได้แต่แก้เองไม่ได้ ต้องลดเลือดผ่าน `TakeDamage()` |
| Abstract Class, Inheritance, Polymorphism | `Enemy.cs`, `KhanomChan.cs`, `ChorMuang.cs`, `BigKhanomChan.cs` | ศัตรูทุกตัวสืบทอดจาก `Enemy` แล้ว override `Move()` ของตัวเอง ส่วน `BigKhanomChan` override `Die()` ให้แตกเป็น `KhanomChan` 2 ตัว |
| Interface | `IDamageable.cs`, `ThongYot.cs` | `StickyRice`, `Enemy` และ `MoKaeng` ใช้ `IDamageable` ทองหยอดจึงเรียก `TakeDamage()` ได้โดยไม่ต้องรู้ว่าโดนอะไร |
| Event | `Health.cs`, `Enemy.cs`, `GameUI.cs` | `GameUI` ฟัง `OnHealthChanged`, `OnDied` และ `OnAnyEnemyKilled` เพื่ออัปเดตเลือด คะแนน และหน้า Game Over |

## ไฟล์ในโปรเจกต์

- `Assets/Scripts/` โค้ดเกม 11 ไฟล์
- `Assets/Scripts/Audio/` เสียง 3 คลาส: `GameAudio` ฟัง Event ชุดเดิม (`OnAnyEnemyKilled`, `OnHealthChanged`, `OnDied`) เพื่อเล่นเสียงและเพลง, `HitSound` และ `PlaySound` จึงเพิ่มเสียงได้โดยไม่ต้องแก้โค้ดเดิม
- `Assets/Scripts/Tools/DemoRecorder.cs` ใช้อัดภาพสำหรับวิดีโอเดโมเท่านั้น ทำงานเมื่อเปิดเกมด้วย `-demo <โฟลเดอร์>`
- `Assets/Sprites/` ภาพตัวละครและพื้นใบตอง · `Assets/Audio/` เสียงประกอบและเพลง
- `Assets/Editor/GameBuilder.cs` สร้างฉาก Prefab UI และไฟล์เกมจากเมนู **Sticky Rice Survivor**: Build Everything (Windows), Build WebGL และ Save Screenshots

## เปิดโปรเจกต์

ใช้ Unity 6000.3.19f1 เปิดผ่าน Unity Hub (Add project from disk) แล้วเปิดฉาก `Assets/Scenes/Main.unity`

## เครดิต

- ภาพตัวละคร พื้น และภาพปกสร้างด้วย Google Gemini
- เสียงประกอบและเพลงแนวระนาดสร้างด้วยโค้ด
