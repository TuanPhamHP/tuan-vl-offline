# Hình giữ chỗ cho mockup Sự kiện tháng (tháng 12, hộp, Tiêu Dao Ngọc). Trong game dùng icon atlas jx2goods, không dùng các hình này.
def s(b): return '<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 64 64">' + b + '</svg>'
def cay(c, them='', y=0): return ''.join(f'<path d="M32 {6+y+i*13}L{50+i*3} {28+y+i*13}Q32 {34+y+i*13} {14-i*3} {28+y+i*13}Z" fill="{c[i]}"/>' for i in (2, 1, 0)) + '<path d="M28 57h8v6h-8z" fill="#6b4222"/>' + them
G = ('#3f9a5c', '#2f834b', '#216b3a')
SAO = 'M32 3l4.500 9 10 1.500-7.200 7 1.700 10L32 25.700 23 30.500l1.700-10-7.200-7 10-1.500z'
bong = lambda *p: ''.join(f'<circle cx="{x}" cy="{y}" r="3.400" fill="{c}"/>' for x, y, c in p)
B = bong((26, 26, '#ff6b5a'), (39, 24, '#ffd35a'), (21, 39, '#6fc8ff'), (34, 38, '#ff6b5a'), (45, 40, '#ffd35a'), (26, 51, '#ffd35a'), (41, 52, '#ff6b5a'))
def hop(a, b, n): return f'<path d="M8 27h48v32H8z" fill="{a}"/><path d="M5 18h54v12H5z" fill="{b}"/><path d="M27 18h10v41H27z" fill="{n}"/><path d="M32 18C14 16 16 3 24 6q6 3 8 12 2-9 8-12c8-3 10 10-8 12z" fill="none" stroke="{n}" stroke-width="4"/>'
H = {
    'hop': s(hop('#8e1f1b', '#b8322a', '#f3c75c')),
    'tdn': s('<path d="M32 5l20 14-5 27-15 13-15-13-5-27z" fill="#2fb3a0"/><path d="M32 5l8 17-8 37-8-37z" fill="#8ff0dc"/><path d="M12 19l12 3 8-17zM52 19l-12 3-8-17z" fill="#5fd6c2"/>'),
    'm1': s(cay(G)),
    'm2': s(bong((0, 0, '#000')) + '<circle cx="22" cy="36" r="15" fill="#d8402f"/><circle cx="43" cy="42" r="13" fill="#e8b93c"/><path d="M18 14h8v8h-8zM39 23h8v7h-8z" fill="#c9a24a"/><circle cx="17" cy="31" r="4" fill="#ff9c8a"/><circle cx="39" cy="38" r="3.500" fill="#fff0b0"/>'),
    'm3': s(f'<g transform="translate(-19 2) scale(1.600)"><path d="{SAO}" fill="#ffd35a" stroke="#c9862a" stroke-width="1.500"/></g>'),
    'a': s(cay(G, bong((27, 27, '#fff'), (38, 38, '#fff'), (24, 50, '#fff'), (43, 52, '#fff')))),
    'b': s(cay(('#c9703a', '#ad5626', '#8f4019'), B)),
    'c': s('<g transform="translate(0 6) scale(1 .94)">' + cay(G, B, 1) + '</g>' + f'<g transform="translate(16 -1) scale(.5)"><path d="{SAO}" fill="#ffe27a" stroke="#c9862a" stroke-width="2"/></g>'),
    'ph': s(''.join(f'<ellipse cx="32" cy="17" rx="9" ry="14" fill="#f28fb5" transform="rotate({i*72} 32 32)"/>' for i in range(5)) + '<circle cx="32" cy="32" r="7" fill="#ffd35a"/>'),
    'da': s('<path d="M32 6l22 18-8 30H18L10 24z" fill="#4a5a78"/><path d="M32 6l8 20-8 28-8-28z" fill="#7f95bd"/>'),
}
