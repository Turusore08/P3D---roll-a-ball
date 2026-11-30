# P3D — Roll-a-Ball (Unity 6.3)

Project ini berisi template `.gitignore` Unity dan seluruh script C# untuk tutorial **3D Beginner Game: Roll-a-Ball (Unity 6.3)** beserta modifikasi tambahan.

## Script yang Tersedia (`Assets/Scripts/`)
- `PlayerController.cs` — Pergerakan bola (`PlayerInput` + `Rigidbody`), koleksi `PickUp`, kondisi menang/kalah, serta modifikasi tambahan.
- `CameraController.cs` — Mengikuti `Player` dengan offset tetap.
- `Rotator.cs` — Memutar objek `PickUp`.
- `EnemyMovement.cs` — Menggerakkan musuh menggunakan `NavMeshAgent` untuk mengejar `Player`.

## Modifikasi Tambahan
Pada `PlayerController.cs`, ditambahkan 3 mekanik ekstra tanpa perlu mengubah aset Input Actions:
1. **Jump (`Space`)**: Melompat saat bola menyentuh lantai (`IsGrounded()`).
2. **Speed Boost (`Left Shift`)**: Menggandakan kecepatan sementara (`boostMultiplier = 2f`, durasi `1.5s`, cooldown `3s`) untuk menghindari Enemy.
3. **Quick Restart (`R`)**: Me-reload scene aktif kapan saja, termasuk setelah layar `You Win!` / `You Lose!`.

## Langkah Penyelesaian di Unity 6.3
1. Buat project **3D (URP)** baru di Unity Hub (Unity 6.3). Jika Unity Hub meminta folder kosong, pindahkan sementara `Assets/`, `.gitignore`, dan `README.md`, buat project, lalu kembalikan ke folder ini.
2. **Scene & Player**:
   - Buat `Ground` (Plane, scale `2, 1, 2`), `Player` (Sphere, `Rigidbody`, `PlayerInput` dengan `DefaultActions`, dan `PlayerController`).
   - Atur `Main Camera` dan pasang `CameraController` (assign `Player`).
   - Buat `Walls` (4 Cube sebagai pembatas arena).
3. **Collectibles (`PickUp`)**:
   - Buat Cube `PickUp`, beri tag **`PickUp`**, centang **Is Trigger** pada `BoxCollider`, tambahkan `Rigidbody` (`Is Kinematic = true`), dan pasang `Rotator.cs`.
   - Jadikan Prefab dan sebarkan 12 buah di arena.
4. **UI (`TextMeshProUGUI`)**:
   - Buat Canvas dengan `CountText` dan `WinText` (TextMeshPro), lalu hubungkan ke `PlayerController`.
5. **AI Navigation (`Enemy`)**:
   - Tambahkan paket **AI Navigation** dari Package Manager jika belum ada.
   - Pasang komponen `NavMeshSurface` pada `Ground` (atau parent arena), atur *Include Layers*, lalu klik **Bake**.
   - Buat `Enemy` (beri tag **`Enemy`**), tambahkan `NavMeshAgent` dan `EnemyMovement.cs` (assign `Player`).
6. **Test & Build**:
   - Jalankan di Play Mode, pastikan tidak ada error di Console, lalu lakukan **File > Build Settings > Build**.
7. **Unggah ke GitHub**:
   ```bash
   git add .
   git commit -m "Complete Roll-a-Ball Unity 6.3 tutorial with Jump/Boost/Restart mod"
   git push -u origin main
   ```
   File `.gitignore` sudah memastikan `Assets/`, `Packages/`, dan `ProjectSettings/` ikut terunggah, sedangkan `Library/`, `Temp/`, dan `Logs/` otomatis diabaikan.
