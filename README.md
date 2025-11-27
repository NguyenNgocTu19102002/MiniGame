# 🕊️ Cuộc Đời Chúa Giê-su - Unity 3D Game

Game 3D kể lại cuộc đời Chúa Giê-su theo Kinh Thánh, được phát triển bằng Unity.

---

## 📁 Cấu Trúc Dự Án

```
Assets/
├── Scripts/
│   ├── Player/
│   │   ├── PlayerMovement.cs      # Điều khiển nhân vật
│   │   └── ThirdPersonCamera.cs   # Camera góc nhìn thứ 3
│   ├── Systems/
│   │   ├── DialogueSystem.cs      # Hệ thống hội thoại
│   │   ├── CutsceneTrigger.cs     # Kích hoạt cutscene
│   │   ├── SceneLoader.cs         # Chuyển cảnh
│   │   ├── GameManager.cs         # Quản lý game tổng thể
│   │   └── AudioManager.cs        # Quản lý âm thanh
│   ├── NPC/
│   │   ├── NPCController.cs       # Điều khiển NPC
│   │   └── NPCTalk.cs             # Hội thoại với NPC
│   ├── Gameplay/
│   │   ├── MissionTrigger.cs      # Trigger các mission
│   │   └── Checkpoint.cs          # Điểm lưu game
│   └── UI/
│       ├── MainMenuUI.cs          # UI Main Menu
│       └── PauseMenuUI.cs         # UI Pause Menu
├── Prefabs/
├── Scenes/
├── UI/
├── Models/
├── Audio/
├── Materials/
└── Animations/
```

---

## 🎮 Hướng Dẫn Cài Đặt

### Yêu Cầu
- Unity 2021.3 LTS trở lên (khuyến nghị 2022.3 LTS)
- TextMeshPro (có sẵn trong Unity)

### Bước 1: Import Dự Án
1. Mở Unity Hub
2. Tạo project mới hoặc mở project hiện có
3. Copy toàn bộ thư mục `Assets` vào project

### Bước 2: Cài Đặt TextMeshPro
1. Vào **Window > TextMeshPro > Import TMP Essential Resources**
2. Import tất cả assets

### Bước 3: Tạo Scenes
1. Tạo các scene theo thứ tự:
   - `00_MainMenu`
   - `01_Birth`
   - `02_Baptism`
   - `03_Ministry`
   - `04_Crucifixion_Resurrection`
2. Thêm vào **Build Settings** (File > Build Settings)

---

## 🎬 4 Chương Theo Kinh Thánh

### Chương 1: Giáng Sinh tại Bethlehem (01_Birth)
- Bối cảnh đêm Noel
- Người chơi điều khiển Giuse hoặc Maria
- Cutscene: Thiên thần báo tin

### Chương 2: Phép Rửa tại Sông Jordan (02_Baptism)
- NPC: Gioan Tẩy Giả
- Trigger cutscene + lời phán từ trời

### Chương 3: Giảng Dạy & Phép Lạ (03_Ministry)
Các mission nhỏ:
- Chữa bệnh
- Giảng trên núi
- Gọi các môn đệ

### Chương 4: Thập Giá & Phục Sinh (04_Crucifixion_Resurrection)
- Tái hiện thập giá
- Chuyển cảnh đặc biệt + ánh sáng phục sinh

---

## 🛠️ Hướng Dẫn Setup Từng Component

### 1. Setup Player

1. Tạo GameObject cho Player (hoặc import model 3D)
2. Thêm các component:
   - `CharacterController`
   - `PlayerMovement.cs`
3. Set tag là **"Player"**
4. Tạo Camera và thêm `ThirdPersonCamera.cs`
5. Kéo Player vào field `Target` của camera

### 2. Setup Dialogue System

1. Tạo **Canvas** với tên `DialogueCanvas`
2. Thêm:
   - Panel (background mờ)
   - TextMeshPro Text (cho nội dung)
   - Button "Next"
3. Tạo Empty GameObject và thêm `DialogueSystem.cs`
4. Kéo các UI elements vào script

### 3. Setup NPC

1. Tạo GameObject cho NPC (hoặc import model)
2. Thêm component:
   - `NPCController.cs` (nếu cần đi tuần)
   - `NPCTalk.cs` (nếu có hội thoại)
   - Collider (IsTrigger = false)
3. Điền các dòng hội thoại trong Inspector

### 4. Setup Cutscene

1. Tạo Timeline (Window > Sequencing > Timeline)
2. Tạo Empty GameObject với:
   - `PlayableDirector`
   - `CutsceneTrigger.cs`
   - Box Collider (IsTrigger = true)
3. Kéo PlayableDirector vào field `Cutscene`

### 5. Setup Mission

1. Tạo Empty GameObject tại vị trí mission
2. Thêm:
   - `MissionTrigger.cs`
   - Box Collider (IsTrigger = true)
3. Điền thông tin mission trong Inspector

---

## ⌨️ Điều Khiển

| Phím | Chức năng |
|------|-----------|
| WASD / Arrows | Di chuyển |
| E | Tương tác với NPC |
| Space / Enter | Tiếp tục hội thoại |
| Escape | Pause menu |

---

## 📝 Checklist Setup Nhanh

- [ ] Import TextMeshPro
- [ ] Tạo 5 scenes và thêm vào Build Settings
- [ ] Setup Player với CharacterController
- [ ] Setup Camera với ThirdPersonCamera
- [ ] Tạo DialogueCanvas và gắn DialogueSystem
- [ ] Thêm GameManager vào scene đầu tiên
- [ ] Thêm AudioManager vào scene đầu tiên
- [ ] Setup MainMenuUI cho scene 00_MainMenu
- [ ] Thêm PauseMenuUI vào các scene gameplay

---

## 🎨 Gợi Ý Asset

### Models (miễn phí)
- [Mixamo](https://www.mixamo.com/) - Characters & Animations
- [Sketchfab](https://sketchfab.com/) - 3D Models
- [Unity Asset Store](https://assetstore.unity.com/) - Free assets

### Âm thanh
- [Freesound](https://freesound.org/) - SFX
- [Incompetech](https://incompetech.com/) - Nhạc nền

### Textures
- [Textures.com](https://www.textures.com/) - Textures miễn phí

---

## 🔧 Troubleshooting

### Lỗi "Missing Reference"
- Kiểm tra các field trong Inspector đã được gắn đúng chưa

### Player không di chuyển
- Kiểm tra đã có `CharacterController` chưa
- Kiểm tra tag "Player"

### Dialogue không hiện
- Kiểm tra `DialogueSystem.Instance` đã được khởi tạo chưa
- Kiểm tra panel và text đã được gắn chưa

---

## 📜 License

Dự án này được tạo cho mục đích giáo dục và truyền đạo.
Hãy tự do sử dụng và phát triển thêm!

---

## 🙏 Credits

- Thiết kế game: [Tên của bạn]
- Dựa trên Kinh Thánh

---

*"Vì Đức Chúa Trời yêu thương thế gian, đến nỗi đã ban Con một của Ngài, hầu cho hễ ai tin Con ấy không bị hư mất mà được sự sống đời đời." - Giăng 3:16*

