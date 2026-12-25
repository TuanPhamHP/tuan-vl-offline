#!/usr/bin/env python3
# Máy chủ thử giả lập cách Cloudflare Workers static assets gửi bản web (đo trên lackiem.phamanhtuan290896.workers.dev ngày 25/12/2026):
# mọi tệp trừ ảnh được nén br thêm một lớp lúc gửi, kể cả tệp .unityweb đã nén sẵn, với header nén br và không có Content-Length
# (Cloudflare gửi chunked); trình duyệt chỉ gỡ lớp ngoài nên nhận lại đúng bytes trên đĩa. Cache-Control như _headers của BuildWeb.
# Thử trên localhost để service worker chạy được (docs/deploy-web.md mục 2).
# Dùng: python3 -I Tools/WebBuild/cfsim.py <cổng> <thư mục web> [thư mục đệm nén]
import functools, hashlib, http.server, os, platform, subprocess, sys, tempfile

PORT, ROOT = int(sys.argv[1]), sys.argv[2]
CACHE = sys.argv[3] if len(sys.argv) > 3 else os.path.join(tempfile.gettempdir(), 'lackiem-cfsim')
SUB = {'Windows': ('win_x86_64', 'brotli.exe'), 'Darwin': ('macos', 'brotli')}.get(platform.system(), ('linux_x86_64', 'brotli'))
BRO = os.path.expanduser('~/Unity/Hub/Editor/6000.7.0f1/Editor/Data/PlaybackEngines/WebGLSupport/BuildTools/Brotli/%s/%s' % SUB)
os.makedirs(CACHE, exist_ok=True)


def nen(path):
    """Bản nén br chất lượng 4 (gần mức Cloudflare nén lúc gửi), lưu đệm theo đường dẫn, thời điểm sửa và cỡ tệp"""
    st = os.stat(path)
    out = os.path.join(CACHE, hashlib.sha1(f'{path}|{st.st_mtime_ns}|{st.st_size}'.encode()).hexdigest() + '.br')
    if not os.path.exists(out):
        subprocess.run([BRO, '--quality', '4', '--force', '--input', path, '--output', out + '.tmp'], check=True)
        os.replace(out + '.tmp', out)
    with open(out, 'rb') as f: return f.read()


class H(http.server.SimpleHTTPRequestHandler):
    def guess_type(self, path):
        if path.endswith('.wasm.unityweb'): return 'application/wasm'
        if path.endswith('.js.unityweb'): return 'application/javascript'
        if path.endswith('.unityweb'): return 'application/octet-stream'
        return super().guess_type(path)

    def do_GET(self):
        url = self.path.split('?')[0]
        path = self.translate_path(url)
        if os.path.isdir(path): path = os.path.join(path, 'index.html')
        if not os.path.isfile(path): self.send_error(404); return
        ctype = self.guess_type(path)
        with open(path, 'rb') as f: data = f.read()
        enc = 'br' in self.headers.get('Accept-Encoding', '') and len(data) > 1024 and not ctype.startswith('image/')
        if enc: data = nen(path)
        self.send_response(200)
        self.send_header('Content-Type', ctype)
        if enc: self.send_header('Content-Encoding', 'br')
        else: self.send_header('Content-Length', str(len(data)))
        self.send_header('Cache-Control', 'public, max-age=31536000, immutable' if url.startswith('/Build/') else 'no-cache')
        self.send_header('Connection', 'close')
        self.end_headers()
        self.wfile.write(data)
        self.close_connection = True


if not os.path.isfile(BRO): sys.exit('Không thấy brotli của Unity ở ' + BRO)
print(f'Giả lập Cloudflare: http://localhost:{PORT}/ phục vụ {ROOT}', flush=True)
http.server.ThreadingHTTPServer(('127.0.0.1', PORT), functools.partial(H, directory=ROOT)).serve_forever()
