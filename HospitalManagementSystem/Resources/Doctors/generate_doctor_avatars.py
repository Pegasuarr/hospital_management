import os
from PIL import Image, ImageDraw, ImageFont

doctors = [
    {
        "id": "master_kim",
        "name": "Master Kim",
        "title": "Boo Yong-joo (Kim Sa-bu)",
        "korean": "김사부 / 부용주",
        "specialty": "Heart",
        "dept": "Triple Board (GS/CS/EM)",
        "season": "Seasons 1, 2 & 3",
        "room": "Surgery Suite 1",
        "color": (220, 38, 38),      # Crimson
        "scrub": (185, 28, 28),
        "hair_color": (35, 30, 25),
        "hair_style": "short_parted",
        "gender": "M"
    },
    {
        "id": "kang_dongjoo",
        "name": "Dr. Kang Dong-joo",
        "title": "General & Trauma Surgeon",
        "korean": "강동주",
        "specialty": "General",
        "dept": "Regional Trauma Center Chief",
        "season": "Season 1 & Season 3",
        "room": "Trauma Suite 101",
        "color": (13, 148, 136),     # Teal
        "scrub": (15, 118, 110),
        "hair_color": (20, 20, 20),
        "hair_style": "modern_comb",
        "gender": "M"
    },
    {
        "id": "yoon_seojung",
        "name": "Dr. Yoon Seo-jung",
        "title": "Cardiothoracic & EM Fellow",
        "korean": "윤서정 (Crazy Whale)",
        "specialty": "Heart",
        "dept": "ER Fast Track Division",
        "season": "Season 1 & Season 3",
        "room": "ER Fast Track 102",
        "color": (220, 38, 38),      # Crimson
        "scrub": (190, 24, 93),
        "hair_color": (50, 30, 20),
        "hair_style": "ponytail_wave",
        "gender": "F"
    },
    {
        "id": "seo_woojin",
        "name": "Dr. Seo Woo-jin",
        "title": "General & Trauma Surgeon",
        "korean": "서우진",
        "specialty": "General",
        "dept": "GS Fellow & Trauma Specialist",
        "season": "Season 2 & Season 3",
        "room": "Surgery Suite 104",
        "color": (2, 132, 199),      # Blue
        "scrub": (3, 105, 161),
        "hair_color": (20, 20, 25),
        "hair_style": "modern_bangs",
        "gender": "M"
    },
    {
        "id": "cha_eunjae",
        "name": "Dr. Cha Eun-jae",
        "title": "Cardiothoracic Surgeon",
        "korean": "차은재",
        "specialty": "Lung",
        "dept": "CS Thoracic & Cardiac Surgery",
        "season": "Season 2 & Season 3",
        "room": "Cardiac Clinic 203",
        "color": (2, 132, 199),      # Cyan
        "scrub": (8, 145, 178),
        "hair_color": (60, 35, 20),
        "hair_style": "long_brunette",
        "gender": "F"
    },
    {
        "id": "park_minguk",
        "name": "Dr. Park Min-guk",
        "title": "Surgical Oncology & Director",
        "korean": "박민국",
        "specialty": "Cancer",
        "dept": "Hospital Co-Director",
        "season": "Season 2 & Season 3",
        "room": "Director Suite 401",
        "color": (124, 58, 237),     # Violet
        "scrub": (109, 40, 217),
        "hair_color": (30, 30, 30),
        "hair_style": "slick_side",
        "gender": "M"
    },
    {
        "id": "cha_jinman",
        "name": "Dr. Cha Jin-man",
        "title": "Cardiothoracic Professor",
        "korean": "차진만",
        "specialty": "Heart",
        "dept": "Trauma Center Chief (S3)",
        "season": "Season 3",
        "room": "Trauma Chief Suite 501",
        "color": (220, 38, 38),      # Crimson
        "scrub": (153, 27, 27),
        "hair_color": (70, 70, 75),
        "hair_style": "mature_graying",
        "gender": "M"
    },
    {
        "id": "bae_moonjeong",
        "name": "Dr. Bae Moon-jeong",
        "title": "Orthopedic Surgery Specialist",
        "korean": "배문정 (Dr. Bones)",
        "specialty": "General",
        "dept": "Bone & Joint Clinic",
        "season": "Season 2 & Season 3",
        "room": "Bone & Joint Clinic 301",
        "color": (13, 148, 136),     # Teal
        "scrub": (15, 118, 110),
        "hair_color": (30, 25, 20),
        "hair_style": "gentle_wavy",
        "gender": "M"
    },
    {
        "id": "yoon_ahreum",
        "name": "Dr. Yoon Ah-reum",
        "title": "Emergency Medicine Specialist",
        "korean": "윤아름",
        "specialty": "General",
        "dept": "Emergency Medicine Resident",
        "season": "Season 2 & Season 3",
        "room": "ER Observation 106",
        "color": (234, 88, 12),      # Orange
        "scrub": (194, 65, 12),
        "hair_color": (40, 25, 15),
        "hair_style": "cute_bob",
        "gender": "F"
    },
    {
        "id": "jung_insoo",
        "name": "Dr. Jung In-soo",
        "title": "ER Chief Specialist",
        "korean": "정인수",
        "specialty": "General",
        "dept": "Emergency Room Senior Chief",
        "season": "Seasons 1, 2 & 3",
        "room": "ER Lead Room 105",
        "color": (13, 148, 136),     # Teal
        "scrub": (17, 94, 89),
        "hair_color": (30, 30, 30),
        "hair_style": "neat_side",
        "gender": "M"
    },
    {
        "id": "do_inbeom",
        "name": "Dr. Do In-beom",
        "title": "General Surgeon",
        "korean": "도인범",
        "specialty": "General",
        "dept": "Geosan Fellow / Doldam Staff",
        "season": "Season 1 & Season 2",
        "room": "Surgery Clinic 103",
        "color": (37, 99, 235),      # Blue
        "scrub": (29, 78, 216),
        "hair_color": (20, 20, 20),
        "hair_style": "sharp_crop",
        "gender": "M"
    },
    {
        "id": "lee_sunwoong",
        "name": "Dr. Lee Sun-woong",
        "title": "Cardiothoracic Fellow",
        "korean": "이선웅",
        "specialty": "Lung",
        "dept": "Trauma CS Fellow (Ex-Navy)",
        "season": "Season 3",
        "room": "Fellow Station 205",
        "color": (2, 132, 199),      # Cyan
        "scrub": (14, 116, 144),
        "hair_color": (20, 20, 20),
        "hair_style": "military_fade",
        "gender": "M"
    },
    {
        "id": "jang_donghwa",
        "name": "Dr. Jang Dong-hwa",
        "title": "General Surgery Resident",
        "korean": "장동화",
        "specialty": "General",
        "dept": "GS Year 3 Resident",
        "season": "Season 3",
        "room": "Resident Room 108",
        "color": (13, 148, 136),     # Teal
        "scrub": (20, 184, 166),
        "hair_color": (35, 25, 20),
        "hair_style": "young_fringe",
        "gender": "M"
    },
    {
        "id": "yang_hojoon",
        "name": "Dr. Yang Ho-joon",
        "title": "Surgical Oncology Specialist",
        "korean": "양호준",
        "specialty": "Cancer",
        "dept": "Surgery Clinic 107",
        "season": "Season 2 & Season 3",
        "room": "Clinic Room 107",
        "color": (124, 58, 237),     # Violet
        "scrub": (126, 34, 206),
        "hair_color": (25, 25, 25),
        "hair_style": "side_part",
        "gender": "M"
    },
    {
        "id": "nam_doil",
        "name": "Dr. Nam Do-il",
        "title": "Chief Anesthesiologist",
        "korean": "남도일",
        "specialty": "General",
        "dept": "Anesthesiology & Pain Medicine",
        "season": "Seasons 1, 2 & 3",
        "room": "OR Prep 201",
        "color": (79, 70, 229),      # Indigo
        "scrub": (67, 56, 202),
        "hair_color": (40, 35, 30),
        "hair_style": "kind_smile",
        "gender": "M"
    },
    {
        "id": "shim_hyejin",
        "name": "Dr. Shim Hye-jin",
        "title": "Anesthesiology Professor",
        "korean": "심혜진",
        "specialty": "General",
        "dept": "ICU & Anesthesia Specialist",
        "season": "Season 2",
        "room": "ICU Office 204",
        "color": (79, 70, 229),      # Indigo
        "scrub": (88, 28, 135),
        "hair_color": (30, 20, 20),
        "hair_style": "chic_bob",
        "gender": "F"
    },
    {
        "id": "yeo_woonyoung",
        "name": "Dr. Yeo Woon-young",
        "title": "Internal Medicine / Ex-Director",
        "korean": "여운영",
        "specialty": "General",
        "dept": "Internal Medicine Clinic",
        "season": "Season 1 & Season 2",
        "room": "Clinic Room 202",
        "color": (100, 116, 139),    # Slate
        "scrub": (71, 85, 105),
        "hair_color": (90, 90, 95),
        "hair_style": "distinguished_gray",
        "gender": "M"
    },
    {
        "id": "song_hyunchul",
        "name": "Dr. Song Hyun-chul",
        "title": "Geosan University Liaison",
        "korean": "송현철",
        "specialty": "General",
        "dept": "Surgical Department Liaison",
        "season": "Season 1 & Season 2",
        "room": "Geosan Liaison Suite 303",
        "color": (100, 116, 139),    # Slate
        "scrub": (71, 85, 105),
        "hair_color": (40, 40, 40),
        "hair_style": "slick_back",
        "gender": "M"
    }
]

out_dir = r"C:\Users\Leangheng Korn\Desktop\HosptalManagement\HospitalManagementSystem\Resources\Doctors"
bin_dir = r"C:\Users\Leangheng Korn\Desktop\HosptalManagement\HospitalManagementSystem\bin\Debug\net9.0-windows\Resources\Doctors"
os.makedirs(out_dir, exist_ok=True)
os.makedirs(bin_dir, exist_ok=True)

# Try loading standard system fonts
def get_font(size, bold=False):
    font_names = ["malgunbd.ttf" if bold else "malgun.ttf", "arialbd.ttf" if bold else "arial.ttf", "segoeui.ttf"]
    for name in font_names:
        try:
            return ImageFont.truetype(name, size)
        except Exception:
            pass
    return ImageFont.load_default()

font_header = get_font(13, bold=True)
font_sub = get_font(10, bold=False)
font_name = get_font(18, bold=True)
font_title = get_font(12, bold=False)
font_badge = get_font(11, bold=True)
font_room = get_font(11, bold=True)
font_korean = get_font(12, bold=True)

W, H = 320, 400

for doc in doctors:
    img = Image.new("RGBA", (W, H), (255, 255, 255, 255))
    draw = ImageDraw.Draw(img)

    # 1. Background
    # Card Border & subtle shadow
    draw.rounded_rectangle([0, 0, W-1, H-1], radius=16, fill=(248, 250, 252), outline=(203, 213, 225), width=2)

    # 2. Top Header (Dark Navy Doldam Hospital banner)
    header_h = 56
    draw.rounded_rectangle([2, 2, W-3, header_h], radius=14, fill=(15, 23, 42))
    draw.rectangle([2, header_h - 14, W-3, header_h], fill=(15, 23, 42)) # square bottom corners

    # Header gold accent line
    draw.line([(10, header_h - 2), (W - 10, header_h - 2)], fill=(217, 119, 6), width=2)

    # Header text
    draw.text((W//2, 16), "DOLDAM REGIONAL HOSPITAL", fill=(255, 255, 255), font=font_header, anchor="mm")
    draw.text((W//2, 34), "돌담병원 • 권역외상센터 (Dr. Romantic)", fill=(203, 213, 225), font=font_sub, anchor="mm")

    # 3. Avatar Portrait Box
    box_x1, box_y1, box_x2, box_y2 = 60, 66, 260, 250
    # Soft circular/curved avatar frame
    draw.rounded_rectangle([box_x1, box_y1, box_x2, box_y2], radius=12, fill=(241, 245, 249), outline=(226, 232, 240), width=1)

    # Gradient-like inner background
    cx = (box_x1 + box_x2) // 2
    head_y = box_y1 + 54
    head_r = 38

    # Doctor Body (Lab coat + scrubs)
    body_top = head_y + 30
    # Shoulders
    draw.ellipse([cx - 70, body_top - 5, cx + 70, box_y2 + 40], fill=(255, 255, 255), outline=(203, 213, 225), width=2)
    # Inner V-neck scrub
    scrub_color = doc["scrub"]
    draw.polygon([(cx - 24, body_top + 10), (cx + 24, body_top + 10), (cx, body_top + 75)], fill=scrub_color)

    # White Lab Coat Lapels
    draw.polygon([(cx - 26, body_top + 8), (cx - 45, body_top + 55), (cx - 10, body_top + 85), (cx - 2, box_y2)], fill=(255, 255, 255))
    draw.polygon([(cx + 26, body_top + 8), (cx + 45, body_top + 55), (cx + 10, body_top + 85), (cx + 2, box_y2)], fill=(255, 255, 255))
    draw.line([(cx - 26, body_top + 8), (cx - 45, body_top + 55), (cx - 2, box_y2)], fill=(203, 213, 225), width=2)
    draw.line([(cx + 26, body_top + 8), (cx + 45, body_top + 55), (cx + 2, box_y2)], fill=(203, 213, 225), width=2)

    # Stethoscope
    steth_color = (71, 85, 105)
    # Tube loops around neck
    draw.arc([cx - 38, body_top + 6, cx + 38, body_top + 70], start=10, end=170, fill=steth_color, width=4)
    # Chest piece bell
    draw.ellipse([cx + 12, body_top + 60, cx + 24, body_top + 72], fill=(148, 163, 184), outline=steth_color, width=2)

    # Neck
    draw.rectangle([cx - 14, head_y + 12, cx + 14, head_y + 36], fill=(254, 215, 170))

    # Face
    draw.ellipse([cx - head_r, head_y - head_r, cx + head_r, head_y + head_r], fill=(254, 215, 170), outline=(251, 146, 60), width=1)

    # Hair
    hair_col = doc["hair_color"]
    style = doc["hair_style"]
    if doc["gender"] == "F":
        if "bob" in style:
            draw.arc([cx - head_r - 6, head_y - head_r - 6, cx + head_r + 6, head_y + head_r + 14], start=160, end=380, fill=hair_col, width=12)
            draw.ellipse([cx - head_r - 2, head_y - head_r - 6, cx + head_r + 2, head_y + 2], fill=hair_col)
        else: # long / ponytail
            draw.rectangle([cx - head_r - 8, head_y - 10, cx - head_r + 4, head_y + 45], fill=hair_col)
            draw.rectangle([cx + head_r - 4, head_y - 10, cx + head_r + 8, head_y + 45], fill=hair_col)
            draw.ellipse([cx - head_r - 3, head_y - head_r - 8, cx + head_r + 3, head_y + 2], fill=hair_col)
    else:
        # Male hair
        draw.ellipse([cx - head_r - 2, head_y - head_r - 8, cx + head_r + 2, head_y - 6], fill=hair_col)
        draw.polygon([(cx - head_r, head_y - 10), (cx + head_r, head_y - 10), (cx + 15, head_y - 20), (cx - 20, head_y - 26)], fill=hair_col)

    # Season Badge Pill on Portrait (Top Right)
    s_text = doc["season"]
    pill_w = 120
    pill_h = 22
    draw.rounded_rectangle([box_x2 - pill_w - 6, box_y1 + 6, box_x2 - 6, box_y1 + 6 + pill_h], radius=11, fill=(30, 41, 59))
    draw.text((box_x2 - pill_w // 2 - 6, box_y1 + 6 + pill_h // 2), s_text, fill=(251, 191, 36), font=font_sub, anchor="mm")

    # ID Clip at top center
    draw.rounded_rectangle([cx - 16, box_y1 - 6, cx + 16, box_y1 + 8], radius=3, fill=(148, 163, 184), outline=(100, 116, 139), width=1)
    draw.rectangle([cx - 4, box_y1 - 10, cx + 4, box_y1 - 6], fill=(71, 85, 105))

    # 4. Doctor Name & Information
    text_y = 265
    draw.text((W//2, text_y), doc["name"], fill=(15, 23, 42), font=font_name, anchor="mm")
    
    text_y += 20
    draw.text((W//2, text_y), f"{doc['korean']}  •  {doc['title']}", fill=(71, 85, 105), font=font_korean, anchor="mm")

    # 5. Specialty Pill Badge & Room
    text_y += 30
    badge_col = doc["color"]
    spec_text = f"★ {doc['specialty'].upper()} SPECIALIST"
    spec_w = 160
    draw.rounded_rectangle([W//2 - spec_w//2, text_y - 12, W//2 + spec_w//2, text_y + 12], radius=12, fill=badge_col)
    draw.text((W//2, text_y), spec_text, fill=(255, 255, 255), font=font_badge, anchor="mm")

    # 6. Department & Room footer
    text_y += 32
    draw.line([(24, text_y - 10), (W - 24, text_y - 10)], fill=(226, 232, 240), width=1)
    draw.text((30, text_y), f"📍 {doc['room']}", fill=(15, 23, 42), font=font_room)
    draw.text((W - 30, text_y), "ACTIVE ON DUTY", fill=(22, 101, 52), font=font_badge, anchor="ra")

    # Save to both Resource folder and output bin
    file_name = f"{doc['id']}.png"
    p1 = os.path.join(out_dir, file_name)
    p2 = os.path.join(bin_dir, file_name)
    img.save(p1, "PNG")
    img.save(p2, "PNG")

print("Generated all 18 Dr. Romantic doctor portraits successfully!")

