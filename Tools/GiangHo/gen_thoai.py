#!/usr/bin/env python3
# Sinh Assets/Game/Core/Data/GiangHoThoaiGen.cs từ kho câu ở mục 6 của docs/thiet-ke/giang-ho-hoi-thoai.md (phần giữa hai dấu kho:begin,
# kho:end). Chạy: python3 -I Tools/GiangHo/gen_thoai.py; thêm --dem để in số câu theo nhóm. Câu sai cú pháp, tính cách, phái, chủ đề,
# chỗ trống lạ thì báo lỗi và không ghi tệp.
import os
import re
import sys

ROOT = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
DOC = os.path.join(ROOT, "docs", "thiet-ke", "giang-ho-hoi-thoai.md")
OUT = os.path.join(ROOT, "Assets", "Game", "Core", "Data", "GiangHoThoaiGen.cs")

TINH = ["tauhai", "caycu", "khoedo", "thanhlag", "gamo", "daigia", "laolang", "tretrau", "totbung", "conbuon", "thayboi", "hong"]
BRANCHES = {
    "thieulam": ["votong", "jx2", "jx3"], "vodang": ["daogia", "jx15"], "ngami": ["jx8", "jx9"], "duongmon": ["jx6", "jx31"],
    "ngudoc": ["jx20", "jx21"], "caibang": ["jx11", "jx12"], "duonggia": ["jx17", "jx18"], "conlon": ["jx23", "jx32"],
    "minhgiao": ["jx25", "jx26", "jx27"], "thuyyen": ["jx29", "jx30"],
}
ACTS = ["mo", "hoi", "dap", "hua", "khia", "cai", "chot", "ai_ok", "ai_khia", "ai_fail"]
PHAI_KINDS = ["tuhao", "choc", "khen", "benh", "bi_choc"]
CAP_KINDS = ["khia", "than"]
TINH_SITS = ["on", "off", "back", "rep_chao", "rep_chui", "rep_hoi", "rep_ten", "rep_mat", "cuoi_chet", "ks_bi", "ks_cuop",
             "pk_gay", "pk_thang", "pk_thua", "an_ui", "cai_end"]
KEYS = {"ten", "me", "ai", "toi", "ban", "goi", "phai", "phai2", "biet", "map", "thanh", "boss", "wb", "lvl", "n", "tier", "item"}
ROLES = "ABCD"
SCENE_KEYS = KEYS | set(ROLES) | {k + r for k in ("phai", "biet", "goi") for r in ROLES}
RELS = "HMBGTD"

errs = []


def err(no, msg):
    errs.append(f"dòng {no}: {msg}")


def check_text(no, t, keys):
    depth = 0
    for i, c in enumerate(t):
        if c == "[":
            if depth: err(no, "ngoặc vuông lồng nhau: " + t)
            depth += 1
        elif c == "]":
            depth -= 1
            if depth < 0: err(no, "thừa dấu ]: " + t)
        elif c == "|" and depth == 0:
            err(no, "dấu | ngoài ngoặc vuông: " + t)
    if depth: err(no, "thiếu dấu ]: " + t)
    for k in re.findall(r"\{([^}]*)\}", t):
        if k not in keys: err(no, "chỗ trống lạ {" + k + "}: " + t)
    if t.count("{") != t.count("}"): err(no, "ngoặc nhọn không khớp: " + t)
    if '"' in t or "\\" in t: err(no, "không dùng dấu nháy kép hay gạch chéo ngược: " + t)


def parse():
    lines = open(DOC, encoding="utf-8").read().split("\n")
    try:
        a = next(i for i, l in enumerate(lines) if l.strip() == "<!-- kho:begin -->")
        b = next(i for i, l in enumerate(lines) if l.strip() == "<!-- kho:end -->")
    except StopIteration:
        sys.exit("không thấy dấu kho:begin, kho:end trong " + DOC)
    chude, chude_ten, phai, cap, tinh, canh = {}, {}, {}, {}, {}, []
    cur = None
    for i in range(a + 1, b):
        no, l = i + 1, lines[i].rstrip()
        if not l.strip(): continue
        if l.startswith("### "):
            m = re.match(r"^### (chude|phai|tinh|canh) ([a-z0-9_]+) — (.+)$", l)
            if m and m.group(1) == "phai": m = re.match(r"^### (phai) ([a-z]+) — (.+)$", l)
            mc = re.match(r"^### cap ([a-z]+) ([a-z]+)$", l)
            if m:
                kind, ident, ten = m.groups()
                # Cùng một chủ đề, phái, tính cách viết thành nhiều đoạn thì gộp lại (đoạn sau thêm câu vào đoạn trước)
                if kind == "chude":
                    chude_ten.setdefault(ident, ten); cur = ("chude", chude.setdefault(ident, {}))
                elif kind == "phai":
                    if ident not in BRANCHES: err(no, "phái lạ " + ident)
                    cur = ("phai", phai.setdefault(ident, {}))
                elif kind == "tinh":
                    if ident not in TINH: err(no, "tính cách lạ " + ident)
                    cur = ("tinh", tinh.setdefault(ident, {}))
                else:
                    if any(c["id"] == ident for c in canh): err(no, "trùng cảnh " + ident)
                    c = {"id": ident, "ten": ten, "chude": None, "vai": "", "loi": [], "no": no}
                    canh.append(c); cur = ("canh", c)
            elif mc:
                x, y = mc.groups()
                if x not in BRANCHES or y not in BRANCHES: err(no, "cặp phái lạ " + l)
                cur = ("cap", cap.setdefault(x + ">" + y, {}))
            else:
                err(no, "tiêu đề lạ: " + l); cur = None
            continue
        if not l.startswith("- ") or cur is None:
            err(no, "dòng lạ: " + l); continue
        kind, box = cur
        if kind == "canh":
            m = re.match(r"^- (chude|vai): (.+)$", l)
            if m:
                box[m.group(1)] = m.group(2).strip(); continue
            m = re.match(r"^- ([A-D]): (.+)$", l)
            if not m: err(no, "câu cảnh sai cú pháp: " + l); continue
            check_text(no, m.group(2), SCENE_KEYS); box["loi"].append((m.group(1), m.group(2))); continue
        m = re.match(r"^- ([a-z_]+)(?: #([a-z]+))?(?: @([a-z,]+))?: (.+)$", l)
        if not m: err(no, "câu sai cú pháp: " + l); continue
        act, y, who, text = m.groups()
        if y and kind != "chude": err(no, "ý (#) chỉ dùng cho câu của chủ đề")
        allowed = {"chude": ACTS, "phai": PHAI_KINDS, "cap": CAP_KINDS, "tinh": TINH_SITS}[kind]
        if act not in allowed: err(no, f"lượt lạ '{act}' trong {kind}")
        ws = who.split(",") if who else []
        for w in ws:
            if w not in TINH: err(no, "tính cách lạ @" + w)
        if kind == "tinh" and ws: err(no, "câu của tính cách không cần @")
        check_text(no, text, KEYS)
        box.setdefault(act, []).append((text, ws, y))
    for c in canh:
        no = c["no"]
        if c["chude"] not in chude: err(no, f"cảnh {c['id']}: chủ đề lạ {c['chude']}")
        if len(c["loi"]) < 3: err(no, f"cảnh {c['id']}: cần ít nhất 3 câu")
        roles = {r for r, _ in c["loi"]}
        if len(roles) < 2: err(no, f"cảnh {c['id']}: cần ít nhất 2 người")
        for tok in c["vai"].split():
            if tok in ("dem", "wb"): continue
            m1 = re.match(r"^([A-D])=([a-z]+)(?:/([a-z0-9]+))?$", tok)
            m2 = re.match(r"^([A-D])@([a-z,]+)$", tok)
            m3 = re.match(r"^([A-D])([A-D])=([HMBGTD](?:,[HMBGTD])*)$", tok)
            if m1:
                s, br = m1.group(2), m1.group(3)
                if s not in BRANCHES: err(no, f"cảnh {c['id']}: phái lạ {s}")
                elif br and br not in BRANCHES[s]: err(no, f"cảnh {c['id']}: nhánh lạ {br}")
                r = m1.group(1)
            elif m2:
                for w in m2.group(2).split(","):
                    if w not in TINH: err(no, f"cảnh {c['id']}: tính cách lạ {w}")
                r = m2.group(1)
            elif m3:
                r = m3.group(1)
                if m3.group(2) not in roles: err(no, f"cảnh {c['id']}: vai {m3.group(2)} không có câu")
            else:
                err(no, f"cảnh {c['id']}: điều kiện lạ {tok}"); continue
            if r not in roles: err(no, f"cảnh {c['id']}: vai {r} không có câu")
        for r, t in c["loi"]:
            for k in re.findall(r"\{([^}]*)\}", t):
                if len(k) >= 2 and k[-1] in ROLES and k[:-1] in ("phai", "biet", "goi") and k[-1] not in roles:
                    err(no, f"cảnh {c['id']}: {{{k}}} nói tới vai không có")
                if k in ROLES and k not in roles: err(no, f"cảnh {c['id']}: {{{k}}} nói tới vai không có")
    for t, acts in chude.items():
        ys = {y for _, _, y in acts.get("dap", [])}
        for _, _, y in acts.get("hoi", []):
            if y and y not in ys and None not in ys: errs.append(f"chủ đề {t}: câu hỏi #{y} không có câu đáp")
        if t != "chung" and "mo" not in acts and "hoi" not in acts: errs.append(f"chủ đề {t}: thiếu câu mở (mo hay hoi)")
    if "chung" not in chude: errs.append("thiếu chủ đề chung")
    for s in BRANCHES:
        if s not in phai: errs.append("thiếu câu của phái " + s)
        else:
            for k in PHAI_KINDS:
                if k not in phai[s]: errs.append(f"phái {s}: thiếu {k}")
    for p in TINH:
        if p not in tinh: errs.append("thiếu câu của tính cách " + p)
    return chude, chude_ten, phai, cap, tinh, canh


def cs(s):
    return '"' + s + '"'


def lines_cs(items, ind):
    out = []
    for text, ws, y in items:
        if y: out.append(f"{ind}LY({cs(y)}, {cs(text)}{''.join(', ' + cs(w) for w in ws)}),")
        else: out.append(f"{ind}L({cs(text)}{''.join(', ' + cs(w) for w in ws)}),")
    return "\n".join(out)


def dict_cs(name, d, comment):
    o = [f"        /// <summary>{comment}</summary>",
         f"        public static readonly Dictionary<string, Dictionary<string, GhLine[]>> {name} = new Dictionary<string, Dictionary<string, GhLine[]>>", "        {"]
    for k, acts in d.items():
        o.append(f"            [{cs(k)}] = new Dictionary<string, GhLine[]>")
        o.append("            {")
        for act, items in acts.items():
            o.append(f"                [{cs(act)}] = new[]")
            o.append("                {")
            o.append(lines_cs(items, "                    "))
            o.append("                },")
        o.append("            },")
    o.append("        };")
    return "\n".join(o)


def main():
    chude, chude_ten, phai, cap, tinh, canh = parse()
    if errs:
        for e in errs: print(e, file=sys.stderr)
        sys.exit(f"{len(errs)} lỗi, chưa ghi tệp")
    def n(d): return sum(len(v) for acts in d.values() for v in acts.values())
    if "--dem" in sys.argv:
        print(f"chủ đề: {len(chude)} nhóm, {n(chude)} câu")
        for t, acts in chude.items(): print(f"  {t}: {sum(len(v) for v in acts.values())}")
        print(f"phái: {n(phai)} câu; cặp phái: {len(cap)} cặp, {n(cap)} câu; tính cách: {n(tinh)} câu")
        print(f"cảnh: {len(canh)} cảnh, {sum(len(c['loi']) for c in canh)} câu")
        print(f"tổng: {n(chude) + n(phai) + n(cap) + n(tinh) + sum(len(c['loi']) for c in canh)} câu")
    o = ["// Sinh bởi Tools/GiangHo/gen_thoai.py từ docs/thiet-ke/giang-ho-hoi-thoai.md mục 6. Đừng sửa tay: sửa tài liệu rồi chạy lại",
         "// python3 -I Tools/GiangHo/gen_thoai.py.",
         "using System.Collections.Generic;", "", "namespace LacKiem.Data", "{",
         "    public static class GiangHoThoaiGen", "    {",
         "        static GhLine L(string t, params string[] tinh) => new GhLine(t, tinh.Length == 0 ? null : tinh);",
         "        static GhLine LY(string y, string t, params string[] tinh) => new GhLine(t, tinh.Length == 0 ? null : tinh, y);", "",
         "        /// <summary>Tên chủ đề theo id</summary>",
         "        public static readonly Dictionary<string, string> CHUDE_TEN = new Dictionary<string, string>", "        {"]
    for k, v in chude_ten.items(): o.append(f"            [{cs(k)}] = {cs(v)},")
    o.append("        };")
    o.append(dict_cs("CHUDE", chude, "Câu theo chủ đề, rồi theo lượt (mo, hoi, dap, hua, khia, cai, chot, ai_ok, ai_khia, ai_fail)"))
    o.append(dict_cs("PHAI", phai, "Câu theo phái, rồi theo loại (tuhao, choc, khen, benh, bi_choc)"))
    o.append(dict_cs("CAP", cap, "Câu riêng của cặp phái \"nói&gt;bị nói\", rồi theo loại (khia, than)"))
    o.append(dict_cs("TINH", tinh, "Câu riêng của tính cách cho các tình huống cũ của giang hồ"))
    o.append("        /// <summary>Cảnh dựng sẵn nhiều lượt: id, tên, chủ đề, điều kiện vai, các câu \"vai:câu\"</summary>")
    o.append("        public static readonly GhCanh[] CANH =")
    o.append("        {")
    for c in canh:
        loi = ", ".join(cs(r + ":" + t) for r, t in c["loi"])
        o.append(f"            new GhCanh({cs(c['id'])}, {cs(c['ten'])}, {cs(c['chude'])}, {cs(c['vai'])}, new[] {{ {loi} }}),")
    o.append("        };")
    o += ["    }", "}", ""]
    open(OUT, "w", encoding="utf-8").write("\n".join(o))
    print("đã ghi", os.path.relpath(OUT, ROOT))


main()
