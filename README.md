# Pendaki (Unity 2022.3 LTS)

## Struktur
- Assets/Scripts: logika game
- Assets/Editor/Builder.cs: membuat scene Semeru dan build
- .github/workflows/build.yml: build APK + EXE

## Clone dan setup
1. `git clone <url-repo>`
2. Pasang Unity Hub, Unity 2022.3 LTS, modul Android Build Support.
3. Buka folder proyek di Unity Hub.

## Build lokal
Jalankan sekali lewat terminal (ganti <Unity> dengan lokasi Unity.exe):
`<Unity> -batchmode -projectPath . -buildTarget Android -executeMethod Builder.Build -customBuildPath build/pendaki.apk -logFile -`
Untuk Windows: `-buildTarget Win64` dan `-customBuildPath build/pendaki.exe`.

## Build di GitHub Actions
1. Aktifkan lisensi Personal di Unity Hub, ambil file `Unity_lic.ulf`
   (Windows: C:\ProgramData\Unity).
2. Di repo: Settings > Secrets and variables > Actions. Buat UNITY_LICENSE (isi file .ulf), UNITY_EMAIL, UNITY_PASSWORD.
3. Push ke branch main, atau buat tag `v1.0` agar masuk Releases.
4. Unduh hasil dari tab Actions.
