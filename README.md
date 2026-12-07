# VR Tour — віртуальний тур корпусом університету

Фінальний проєкт з дисципліни «Технології AR та VR». VR-застосунок для Meta Quest 2 / 3 / 3S: користувач проходить корпус університету — навчальну аудиторію 305 і лаборантську, з'єднані дверима, — бере предмети, активує об'єкти променем, читає інформацію про приміщення і чує просторовий звук.

**Package Name:** `com.chnu.vrtour.syrbu`  
**Стартова сцена:** `Assets/Scenes/VRTour.unity` (єдина сцена туру)

![Головне меню туру](Docs/screenshots/01_start_menu.png)

## Сценарій
1. Запуск — перед користувачем головне меню «Віртуальний тур університетом» (рухатися ще не можна).
2. «Почати» — меню зникає, вмикаються переміщення.
3. Аудиторія: стенд з предметами, підставка для кубка (сокет), глобус, колонка, лампа, плакат, вимикач світла.
4. Через двері праворуч — лаборантська: скляний стіл, шафа, радіо.
5. У кожному приміщенні — кнопка «i» з описом.
6. «Вихід» у меню — застосунок закривається.

## Керування (контролери Quest)
| Дія | Кнопка |
|---|---|
| Плавний рух | лівий стік |
| Поворот (Snap Turn) | правий стік вліво / вправо |
| Розворот на 180° | правий стік назад |
| Телепортація | правий стік вперед → навести дугу на синю зону → відпустити |
| Взяти / кинути предмет | Grip (бічна кнопка), рукою біля предмета |
| Активувати об'єкт променем | навести промінь → Grip |
| Натиснути кнопку UI | навести промінь → Trigger |

Панель «Налаштування комфорту» (біля вікон): кут повороту 30° / 45° / 90°, плавний поворот, віньєтка, швидкість руху.

## Що реалізовано
- **Простір:** 2 приміщення в реальному масштабі (стеля 3.5 м, двері 2.2 м), 16 різних 3D-моделей, матеріали: матовий (стіни, тканина), глянцевий (пластик), металевий (хром), з Normal Map (паркет), емісивний (лампи), прозорий (скло).
- **Взаємодія:** предмети з XR Grab Interactable + Rigidbody (кубок, колба, куля, ноутбук, книги…); об'єкти для променя — вимикач (світло), колонка (звук), глобус (анімація), плакат (колір), настільна лампа; сокет з фільтром `SocketItemFilter` — приймає лише кубок.
- **Переміщення:** 6 Teleport Area + 2 Teleport Anchor в обох приміщеннях, плавний рух 1.5 м/с (комфортна швидкість ходьби, менше нудить), Snap Turn 45°, Tunneling Vignette, Character Controller (крізь стіни й меблі не пройти).
- **Освітлення:** Directional Light (Mixed), Trilight Environment, 10 Point і 3 Spot Lights, Baked GI (Baked Indirect), Light Probes в обох приміщеннях, Reflection Probes.
- **Звук:** амбієнт дощу, 3D-джерела (годинник, проєктор, радіо, дощ біля вікна, колонка), звуки захоплення/падіння предметів та активації; імпорт — Vorbis, Force To Mono, Load Type залежно від тривалості.
- **UI:** World Space Canvas + Tracked Device Graphic Raycaster, EventSystem з XR UI Input Module, головне меню 80×60 см на відстані 1.6 м, інформаційні панелі в кожному приміщенні, підсвічування і звук кнопок.

## Розв'язання конфліктів
- До натискання «Почати» провайдери руху вимкнені (`MainMenuController`).
- Окремі Interaction Layers: `Direct` — предмети для рук, `Ray` — об'єкти для променя, `Teleport` — зони телепортації. Промінь телепорту не взаємодіє з UI.
- Предмети на фізичному шарі `Grabbable`, гравець — `Player`; зіткнення між ними вимкнені в Layer Collision Matrix, тож предмет у руці не штовхає гравця.
- Предмети, які можна брати, не статичні — їх освітлюють Light Probes.
- Інформаційні панелі закріплені на стіні поруч з кнопкою.

## Структура
```
Assets/
  Scenes/      VRTour.unity
  Scripts/     Interaction/, Locomotion/, UI/
  Prefabs/     Chair, Desk, InfoPoint, TeleportZone
  Materials/   Textures/   Models/   Audio/   UI/   Shaders/
```

## Версії
- Unity **6000.6.10f1** (Built-in Render Pipeline)
- XR Interaction Toolkit **3.7.0** (+ Starter Assets)
- OpenXR Plugin **1.19.0** (Meta Quest Support, Oculus Touch Controller Profile)
- XR Plug-in Management **4.6.1**
- Input System **1.20.1**, XR Core Utilities **2.6.0**, uGUI / TextMeshPro **2.0.0**

## Збірка
Android, IL2CPP, ARM64, Minimum API Level 29, OpenGLES3, Linear, ASTC, Development Build вимкнено.  
File → Build Profiles → Android / Meta Quest → Build → `Builds/VRTour_Syrbu_v1.apk`.

## Джерела ресурсів
- 3D-моделі меблів — [Kenney Furniture Kit](https://kenney.nl/assets/furniture-kit), ліцензія CC0.
- XR Origin, контролери, віньєтка — Starter Assets з XR Interaction Toolkit (Unity Companion License).
- Шрифт — Liberation Sans (SIL Open Font License), з TextMesh Pro Essentials.
- Текстури (паркет, дерево, плакат, Normal Map) — згенеровані процедурно автором.
- Звуки — згенеровані процедурно автором.
