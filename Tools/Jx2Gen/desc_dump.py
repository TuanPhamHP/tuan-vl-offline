# Bảng đối chiếu chiêu JX2 với SkillsJx2.cs để rà soát bằng mắt: mỗi chiêu chính in mô tả client JX2 (EffectDesc) đã thay số ở cấp 1
# và cấp cao nhất (giá trị magic của chính chiêu hoặc chiêu con được nhắc tới), chuỗi chiêu con, đạn, rồi dòng SkillDef đang sinh.
# Chạy: python3 -I Tools/Jx2Gen/desc_dump.py <route|all> [thư mục ra]; mặc định in ra màn hình. Chỉ đọc JSON như dữ liệu.
import os, re, sys
sys.path.insert(0, os.path.dirname(os.path.abspath(__file__)))
import jx2skill as J  # noqa: E402

SRC = '/home/tuanpham/personal/jx2-assets/catalog/rules/skills'
HERE = os.path.dirname(os.path.abspath(__file__))
CS = os.path.join(HERE, '../../Assets/Game/Core/Data/SkillsJx2.cs')
DB = J.Db(SRC)


def fmt(v):
    if v is None: return '?'
    return ('%d' % v) if abs(v - round(v)) < 1e-6 else ('%.2f' % v)


def magic_txt(s, group, i, lv):
    l = J.magics(s, group)
    if i >= len(l): return '?%s_%d' % (group, i)
    e = l[i]; parts = []
    for k in ('x', 'y', 'z', 'a', 'b', 'c', 'd', 'e', 'f', 'm'):
        v = J.mv(e, 'damage_factor_' + k, lv)
        if v: parts.append('%s=%s' % (k, fmt(v)))
    px = J.mv(e, 'probability_factor_x', lv)
    if px: parts.append('p=%s%%' % fmt(px))
    return '{%s %s}' % (e.get('magic'), ' '.join(parts))


def plain(s, a, lv):
    for g in ('base', 'cost', 'missle'):
        v = J.attr(s, g, a, lv)
        if v is not None: return v
    v = J.default(s, a)
    if v is not None: return v
    if a == 'skill_missle_num': return (J.missile(s, lv) or {}).get('n')
    return None


def render(s, lv):
    d = (s.get('client') or {}).get('EffectDesc') or ''
    def rep(m):
        body = m.group(1); tgt = s
        mm = re.match(r'(\d+)=(.*)$', body)
        if mm: tgt = DB.get(mm.group(1)) or {}; body = mm.group(2)
        key = re.match(r'[a-z_]*[a-z](?:_\d+)?', body)
        if not key: return '[%s]' % body
        k = key.group(0); rest = body[len(k):]
        g = re.match(r'(state|damage|imme)_(\d+)$', k)
        if g: v = magic_txt(tgt, g.group(1), int(g.group(2)), lv)
        else: v = fmt(plain(tgt, k, lv))
        return '[%s%s%s=%s]' % ((mm.group(1) + ':') if mm else '', k, rest, v)
    d = re.sub(r'\[=([^\]]*)\]', rep, d)
    d = re.sub(r'<color=[^>]*>', '', d).replace('<enter>', '\n    ')
    return d.strip()


def chain(s, lv):
    out = []
    nodes = [(x, t, 'chuỗi' if i else 'chính') for i, (x, t) in enumerate(J.node_chain(DB, s, lv, J.attr(s, 'base', 'skill_burst_time', lv) or s.get('BurstTime') or 0))]
    if s.get('FollowingSkillID') and DB.get(s['FollowingSkillID']): nodes.append((DB.get(s['FollowingSkillID']), 0, 'xung kích'))
    i = 0
    while i < len(nodes) and len(nodes) < 30:
        x, t, w = nodes[i]
        for k, tk, ww in J.extra_nodes(DB, x, t, lv):
            if not any(k is y for y, _, _ in nodes): nodes.append((k, tk, ww))
        i += 1
    for x, t, w in nodes:
        mi = J.missile(x, lv); dm = [magic_txt(x, 'damage', j, lv) for j in range(len(J.magics(x, 'damage')))]
        st = [magic_txt(x, 'state', j, lv) for j in range(len(J.magics(x, 'state')))]
        im = [magic_txt(x, 'imme', j, lv) for j in range(len(J.magics(x, 'imme')))]
        ms = ''
        if mi: ms = ' đạn n=%s form=%s gd=%s wait=%s life=%s speed=%s dmgw=%s int=%s' % (mi['n'], mi['form'], mi['gd'], mi['wait'], fmt(mi['life']), fmt(mi['speed']), fmt(mi['dmgw']), fmt(mi['int']))
        out.append('  - [%s @%s] %s %s Type=%s Burst=%s Use=%s%s' % (w, fmt(t), x['id'], x.get('name', ''), x.get('Type'), x.get('BurstTime'), x.get('UseRange'), ms))
        for l in (dm, st, im):
            if l: out.append('      ' + ' '.join(l))
    return out


def cs_lines():
    r = {}
    for line in open(CS, encoding='utf-8'):
        m = re.search(r'new SkillDef \{ Id = "([^"]+)"', line)
        if m: r[m.group(1)] = re.sub(r'(Color|Icon|Fx) = "[^"]*", ', '', line.strip())
    return r


def dump(route):
    cs = cs_lines(); d = DB.route[route]; out = ['# Route %s %s' % (route, d.get('route_name', '')), '']
    for s in d['skills']:
        if not s.get('is_main'): continue
        mx = max(2, min(20, int(s.get('MaxLevel') or 10)))
        cl = s.get('client') or {}
        out.append('## %s %s (Type %s, tối đa %s, cấp game %s)' % (s['id'], s['name'], s.get('Type'), s.get('MaxLevel'), mx))
        out.append('Loại client: %s' % re.sub(r'<[^>]*>', '', cl.get('Type') or ''))
        out.append('Mô tả: %s' % (cl.get('Desc') or ''))
        for k in range(1, 4):
            if cl.get('SubSkill%dName' % k): out.append('Chiêu phụ: %s: %s' % (cl['SubSkill%dName' % k], re.sub(r'<[^>]*>', '', cl.get('SubSkill%dDesc' % k) or '')))
        out.append('Cấp 1:\n    ' + render(s, 1))
        out.append('Cấp %d:\n    ' % mx + render(s, mx))
        out.append('Chuỗi (cấp %d):' % mx); out += chain(s, mx)
        out.append('Đang sinh: ' + cs.get('jx%d' % s['id'], '(không có)'))
        out.append('')
    return '\n'.join(out)


if __name__ == '__main__':
    which = sys.argv[1] if len(sys.argv) > 1 else 'all'
    dst = sys.argv[2] if len(sys.argv) > 2 else None
    routes = sorted(r for r in DB.route if r not in (0, 99)) if which == 'all' else [int(which)]
    for r in routes:
        txt = dump(r)
        if dst: open(os.path.join(dst, 'route-%d.md' % r), 'w', encoding='utf-8').write(txt + '\n')
        else: print(txt)
