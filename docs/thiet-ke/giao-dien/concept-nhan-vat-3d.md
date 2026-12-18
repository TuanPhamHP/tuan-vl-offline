# Prompt concept nhân vật chính 3D (bản 2, 18/12/2026)

Tham chiếu chính cho model 3D nam (mốc M0 của [nhan-vat-3d.md](nhan-vat-3d.md)). Prompt do chủ dự án viết; agent thiết kế sửa theo góp ý ngày 18/12. Ảnh ở `Art/_Example/nhan-vat-3d/concept-v2/`.

Viết bằng tiếng Anh vì công cụ tạo ảnh hiểu tốt hơn. Dán vào Midjourney v7, ChatGPT (GPT Image), Gemini (Imagen), Seedream, Kling hay FLUX.1-dev/pro. Tỉ lệ 3:4 hoặc 2:3 cho ảnh toàn thân; Midjourney thêm `--ar 2:3 --style raw --v 7`. Công cụ không có ô phủ định thì gộp phần 5 vào cuối prompt dạng "Avoid: ...".

Mục tiêu so với bản 1: hết dáng đứng cứng; lụa có nếp gấp và độ bay; thêu, kim loại, linh thạch có chất liệu; mặt có thần; ánh sáng điện ảnh. Linh quang tạm màu xanh ngọc (cyan); màu theo phái làm sau.

## Quy tắc hình đã chốt (18/12)

- **Mặt và tóc:** giữ như ảnh `1-chu-dao.png`: nam trẻ, mắt sắc, tóc đen dài buộc đuôi cao, trâm pha lê xanh ngọc trong (viết "clear cyan crystal ... not green jade", không viết "jade crystal" vì công cụ vẽ thành ngọc xanh lá đục).
- **Linh mạch:** đường sáng hình học mảnh, gấp góc vuông như mạch in, chạy theo đường may; không phải tia sét, không phải vết nứt.
- **Sáu bậc áo 0–5**, khớp `gearTier`. Bậc 0 là áo làng sờn nhẹ, lành lặn, không rách. Bậc 4 kín người, áo khép và giáp ngực, không hở ngực, bụng.

## 1. Ảnh chủ đạo, dáng động

```
Cinematic full body shot of a young male xianxia sword immortal, photorealistic 3D character, Unreal Engine 5 quality render, dynamic mid-action pose leaping forward, left hand forming a sword-seal gesture with two fingers raised, a translucent crystal sword flying beside him leaving a ribbon of cyan light, intricate layered silk hanfu in ivory white and jade green, realistic fabric folds and subsurface sheen on the silk, embroidered cloud patterns, wide sleeves and robe hem billowing in strong wind, thin glowing cyan spirit-vein circuitry woven into the embroidery along every seam, a faceted glowing spirit crystal core set in the belt buckle casting cyan light on the fabric, engraved silver bracers, long black hair in a high topknot with a clear cyan crystal hairpin (translucent glass-like crystal, not green jade), loose strands blowing, handsome East Asian face with sharp determined eyes and natural skin texture, misty mountain cliff temple in the background, volumetric god rays, rim light, shallow depth of field, ultra detailed, 8k
```

## 2. Bảng quay góc

```
Professional 3D character turnaround sheet of the same young male xianxia sword immortal, four views side by side: front, three-quarter, side, back, neutral A-pose with arms slightly away from the body, consistent design across views, layered ivory white and jade green silk hanfu with wide sleeves, embroidered cloud patterns with thin glowing cyan spirit-vein circuitry along the seams, faceted spirit crystal core in the belt, engraved silver bracers, high-collared inner robe, fitted trousers, knee-high soft leather boots with silver toe caps, long black hair in a high topknot with a clear cyan crystal hairpin (translucent glass-like crystal, not green jade), realistic proportions 7 heads tall, photorealistic PBR materials, even studio lighting, plain light grey background, orthographic camera, character design reference for 3D modeling, highly detailed
```

## 3. Bảng chi tiết chất liệu

```
Character detail sheet, close-up studies for a xianxia sword immortal costume: the faceted spirit crystal belt core with silver filigree setting and inner cyan glow; embroidered silk sleeve edge with thin geometric circuit-like cyan light lines following the seams, clean right-angle traces stitched like gold thread, not lightning, not cracks; engraved silver bracer with a small crystal socket; clear cyan crystal hairpin (translucent glass-like crystal, not green jade); the translucent crystal sword blade with etched glowing runes and a wrapped hilt; the face in three-quarter view with natural skin, defined eyes and black hair strands; each study labeled by framing only, no text, photorealistic macro rendering, studio lighting, dark neutral background, highly detailed materials
```

## 4. Sáu bậc áo (0–5)

```
Costume progression lineup of the same young male xianxia hero standing in a row, six versions from left to right, same handsome young East Asian face with sharp eyes and the same long black hair in a high ponytail topknot with a small crystal hairpin in all six, realistic proportions 7 heads tall: 1. village youth in lightly worn plain undyed hemp tunic and trousers, neat and intact, slightly faded, not torn, not ragged, cloth-wrapped wrists, tiny crystal pendant; 2. long belted hemp robe with faintly glowing sleeve hems; 3. wandering swordsman in two-layer robe, long scarf, leather bracers, small crystal on the belt; 4. martial warrior with engraved dark silver pauldrons and wide-sleeved outer robe; 5. fully clothed, closed robe with a fitted chest armor plate covering the whole torso, half-body spirit-rune armor, one-shoulder short cape, crystal core on the chest plate, no exposed chest or abs; 6. sword immortal in layered ivory and jade green silk robes, floating silk ribbons behind the back, soft cyan aura. Spirit veins on versions 2 to 6: thin geometric circuit-like cyan light lines following the seams, clean right-angle traces like a printed circuit, not lightning, not cracks, glow intensity increasing from left to right. Photorealistic 3D render, consistent lighting, plain dark grey background, full body, highly detailed.
```

## 5. Phủ định

```
chibi, cartoon, flat colors, stiff pose, symmetrical frozen stance, sandals, bare toes, plastic skin, blurry face, extra fingers, deformed hands, text, watermark, logo, modern clothing, wires, screens, mechanical robot parts, torn rags, bare chest, exposed abs, lightning patterns, cracks
```

## 6. Ảnh đã tạo (Figma AI, GPT Flare, khoảng 9 credit mỗi ảnh)

| Ảnh | Nhận xét |
| --- | --- |
| `1-chu-dao.png` | Dáng bay, lụa, kiếm pha lê, trâm đúng ý. Chất CG game bán thực, chưa thành ảnh chụp kiểu Unreal. Ảnh gốc cho mặt và tóc |
| `2-quay-goc.png` | Bốn góc nhất quán, dáng chữ A; dùng làm tham chiếu dựng model |
| `3-chat-lieu.png` | Linh hạch đai, mép tay áo có linh mạch, hộ uyển bạc, trâm, kiếm, mặt 3/4 |
| `4-sau-bac-ao.png` | Đã sửa ba điểm: bậc 0 lành lặn, bậc 4 kín ngực, linh mạch gấp góc vuông |

Hạn chế: Figma AI không nhận ảnh dẫn, nên mặt giữa các ảnh chỉ gần giống nhờ mô tả, chưa trùng khít. Muốn khóa mặt thì cần công cụ có tham chiếu nhân vật (Midjourney `--cref`, ChatGPT tải ảnh lên).
