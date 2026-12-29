# Tên dòng thuộc tính dùng chung cho các script sinh bảng: dòng phần trăm công của server ("Ngoại công /1%", "Nội công tăng /v1%",
# "Ngoại công tăng %d%%", "Nội công cơ bản +8%") ghi thành "Công kích ngoại công …", "Công kích nội công …" để không lẫn với tiềm năng
# Nội Công (chủ dự án chốt 29/12/2026). Dòng cộng điểm tiềm năng ("Nội công tăng %d", không có dấu %) giữ nguyên.
import re

ATK_PCT = re.compile(r'(?<!Công kích )\b(Ngoại|Nội) công(?=(?: tăng| cơ bản)? ?\+? ?(?:/v?1|%d|\{\d+\}|\d+) ?%)')


def atk_pct(s):
    """Đổi mọi tên dòng phần trăm công trong chuỗi s; gọi lại trên chuỗi đã đổi thì không đổi thêm"""
    return ATK_PCT.sub(lambda m: 'Công kích ' + m.group(1).lower() + ' công', s)
