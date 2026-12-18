# /// script
# requires-python = ">=3.10"
# dependencies = ["gradio_client>=1.0", "pillow>=10", "numpy>=1.26", "trimesh>=4", "scipy>=1.11"]
# ///
"""
Dựng model 3D cho nhân vật bằng công cụ AI công khai trên Hugging Face, và chuẩn bị tệp cho Mixamo
(docs/thiet-ke/giao-dien/nhan-vat-3d.md, docs/thiet-ke/giao-dien/m1-mixamo.md).

  uv run scripts/gen_model.py api
  uv run --with "rembg[cpu]" scripts/gen_model.py cut <bảng.png> <ra.png> x0 y0 x1 y1 [--size 1024] [--matte rembg|flat]
  uv run scripts/gen_model.py model <ảnh.png> <model.glb> [số lần thử] [--seed N] [--tex 1024|1536|2048] [--simplify 0.9..0.98]
  uv run scripts/gen_model.py model-multi <model.glb> <ảnh1.png> <ảnh2.png> [...] [--tries N] [--algo stochastic|multidiffusion] [--seed N] [--tex N] [--simplify N]
  uv run scripts/gen_model.py obj <model.glb> <thư mục ra> [--height 1.8]
  uv run scripts/gen_model.py concept <ảnh.png> "<mô tả>" [seed]

api: in các endpoint của Space TRELLIS (view_api, không tốn GPU, không gửi token).
cut: cắt một nhân vật khỏi bảng concept, tách nền thành trong suốt (rembg isnet-general-use; thiếu rembg thì loang màu nền phẳng),
  đệm vuông. TRELLIS dùng thẳng kênh alpha, không tự tách nền lại.
model: TRELLIS (giấy phép MIT) dựng từ một ảnh, ra glb có texture, chưa có xương.
model-multi: TRELLIS chế độ nhiều ảnh (tab Multiple Images của Space): các góc của cùng một nhân vật, ảnh đầu là góc chính.
  stochastic tốn GPU như một ảnh; multidiffusion trộn mọi ảnh ở mỗi bước, tốn hơn.
obj: đổi glb sang OBJ + MTL + PNG và nén zip để tải lên Mixamo (Mixamo không nhận glb). Đặt chân ở gốc, giữa người ở trục đứng,
  phóng để người cao --height đơn vị (mặc định 1,8, Mixamo hiểu là mét).
concept: FLUX.1-schnell (Apache 2.0), ảnh 1024x1024.

Hạn mức GPU miễn phí (ZeroGPU) của Hugging Face rất thấp: mỗi lần dựng xin 120 giây GPU. Hết hạn mức thì lệnh model chờ 10 phút rồi
thử lại theo số lần thử. Token đọc từ biến môi trường HF_TOKEN hoặc tệp .env ở gốc repo (đã có trong .gitignore), đọc lại mỗi lần
thử; không có token vẫn chạy được nhưng hạn mức thấp hơn. Script không bao giờ in token.
"""
import os, shutil, sys, time, zipfile
from pathlib import Path

ROOT = Path(__file__).resolve().parent.parent
TRELLIS = 'trellis-community/TRELLIS'


def token() -> str | None:
    t = os.environ.get('HF_TOKEN', '').strip()
    env = ROOT / '.env'
    if not t and env.exists():
        for line in env.read_text(encoding='utf-8').splitlines():
            k, _, v = line.partition('=')
            if k.strip() == 'HF_TOKEN':
                t = v.strip().strip('"').strip("'")
    return t or None


def safe(msg: object) -> str:
    """Che token nếu lỡ xuất hiện trong thông báo lỗi"""
    s, t = str(msg), token()
    return s.replace(t, '***') if t else s


def client(space: str, auth: bool = True):
    from gradio_client import Client
    return Client(space, token=token() if auth else None, verbose=False)


def path_of(x) -> str:
    """Đường dẫn tệp trong kết quả gradio (chuỗi, dict có path, hoặc mục gallery có image)"""
    if isinstance(x, str):
        return x
    if isinstance(x, (list, tuple)):
        return path_of(x[0])
    if isinstance(x, dict):
        if 'image' in x:
            return path_of(x['image'])
        if x.get('path'):
            return x['path']
    raise ValueError(f'không đọc được đường dẫn từ kết quả: {str(x)[:120]}')


def opts(a: list[str], spec: dict[str, type]) -> tuple[list[str], dict]:
    """Tách cờ --tên giá trị khỏi tham số vị trí"""
    pos, kv, i = [], {}, 0
    while i < len(a):
        if a[i].startswith('--') and a[i][2:] in spec and i + 1 < len(a):
            kv[a[i][2:]] = spec[a[i][2:]](a[i + 1]); i += 2
        else:
            pos.append(a[i]); i += 1
    return pos, kv


# ---------- api ----------

def api() -> None:
    client(TRELLIS, auth=False).view_api(print_info=True)


# ---------- cut ----------

def matte_flat(c, bg):
    """Tách nền phẳng: loang từ mép vùng cắt qua điểm gần màu nền, mép mềm; bóng đổ xám dưới chân cũng tính là nền"""
    import numpy as np
    d = np.abs(c - bg).max(2)
    lo, hi = 3, 10

    def flood(cand):
        reach = np.zeros_like(cand)
        reach[0, :] = cand[0, :]; reach[-1, :] = cand[-1, :]; reach[:, 0] = cand[:, 0]; reach[:, -1] = cand[:, -1]
        while True:
            g = reach.copy()
            g[1:] |= reach[:-1]; g[:-1] |= reach[1:]; g[:, 1:] |= reach[:, :-1]; g[:, :-1] |= reach[:, 1:]
            g &= cand
            if (g == reach).all():
                return reach
            reach = g

    cand = d < hi
    reach = flood(cand)
    ys = np.nonzero(~reach)[0]
    if len(ys):
        y_top, y_bot = ys.min(), ys.max()
        lum, chroma = c.mean(2), c.max(2) - c.min(2)
        shadow = (chroma < 7) & (lum < bg.mean() - 2) & (lum > bg.mean() - 70)
        shadow[: int(y_bot - 0.1 * (y_bot - y_top))] = False
        reach = flood(cand | shadow)
    return np.where(reach, np.clip((d - lo) / (hi - lo), 0, 1), 1.0)


def matte_rembg(c):
    """Tách nền bằng rembg (isnet-general-use, tải mô hình 179 MB lần đầu vào ~/.u2net); không có rembg thì trả None"""
    try:
        from rembg import remove, new_session
    except ImportError:
        return None
    import numpy as np
    from PIL import Image
    out = remove(Image.fromarray(c.astype(np.uint8), 'RGB'), session=new_session('isnet-general-use'))
    a = np.asarray(out.convert('RGBA'))[:, :, 3] / 255.0
    return np.where(a < 0.04, 0, a)


def cut(sheet: str, out: str, box: tuple[int, int, int, int], size: int = 1024, matte: str = 'rembg', margin: float = 0.06) -> None:
    """
    Cắt vùng box khỏi bảng concept, tách nền thành trong suốt, đệm vuông size × size. matte = rembg (sạch hơn: không dính bóng đổ,
    giữ giày tối; chạy bằng `uv run --with "rembg[cpu]" ...`) hoặc flat (chỉ numpy: loang màu nền từ mép).
    """
    import numpy as np
    from PIL import Image
    a = np.asarray(Image.open(sheet).convert('RGB')).astype(np.int16)
    border = np.concatenate([a[:8].reshape(-1, 3), a[-8:].reshape(-1, 3), a[:, :8].reshape(-1, 3), a[:, -8:].reshape(-1, 3)])
    x0, y0, x1, y1 = box
    c = a[y0:y1, x0:x1]
    flat = matte_flat(c, np.median(border, 0))
    net = matte_rembg(c) if matte == 'rembg' else None
    if net is None:
        if matte == 'rembg':
            print('Chưa có rembg, dùng cách tách nền phẳng (chạy kèm --with "rembg[cpu]" để tách sạch hơn).')
        alpha = flat
    else:
        # rembg bỏ được bóng đổ nhưng coi vải trắng, mũi giày bạc là nửa trong suốt; chỗ màu khác hẳn nền mà rembg giữ lại thì đặc hẳn
        alpha = np.where((flat >= 0.999) & (net > 0.1), 1.0, net)
    rgba = np.dstack([c.astype(np.uint8), (alpha * 255).astype(np.uint8)])
    ys, xs = np.nonzero(alpha > 0.5)
    rgba = rgba[ys.min():ys.max() + 1, xs.min():xs.max() + 1]
    fig = Image.fromarray(rgba, 'RGBA')
    k = size * (1 - 2 * margin) / max(fig.size)
    fig = fig.resize((max(1, round(fig.width * k)), max(1, round(fig.height * k))), Image.LANCZOS)
    canvas = Image.new('RGBA', (size, size), (0, 0, 0, 0))
    canvas.paste(fig, ((size - fig.width) // 2, (size - fig.height) // 2), fig)
    Path(out).parent.mkdir(parents=True, exist_ok=True)
    canvas.save(out)
    print('Ảnh đầu vào:', out, f'(nhân vật {fig.width}x{fig.height} trong {size}x{size})')


# ---------- model ----------

def generate(c, image: str, multi: list[str], seed: int, algo: str, tex: int, simplify: float, out: str) -> None:
    from gradio_client import handle_file
    r = c.predict(image=handle_file(image), multiimages=[{'image': handle_file(p), 'caption': None} for p in multi],
                  seed=seed, ss_guidance_strength=7.5, ss_sampling_steps=12, slat_guidance_strength=3.0, slat_sampling_steps=12,
                  multiimage_algo=algo, mesh_simplify=simplify, texture_size=tex, api_name='/generate_and_extract_glb')
    glb = path_of(r[2] if r[2] else r[1])
    Path(out).parent.mkdir(parents=True, exist_ok=True); shutil.copy(glb, out)
    print('Model 3D:', out)


def start(c) -> None:
    try:
        c.predict(api_name='/start_session')
    except Exception:
        pass


def model(img: str, out: str, seed: int, tex: int, simplify: float) -> None:
    from gradio_client import handle_file
    c = client(TRELLIS); start(c)
    c.predict(api_name='/lambda')  # tab Single Image: is_multiimage = False cho phiên này
    pre = c.predict(image=handle_file(img), api_name='/preprocess_image')
    generate(c, path_of(pre), [], seed, 'stochastic', tex, simplify, out)


def model_multi(imgs: list[str], out: str, seed: int, algo: str, tex: int, simplify: float) -> None:
    """Space giữ cờ is_multiimage trong gr.State của phiên: chọn tab Multiple Images (/lambda_1) rồi mới dựng trong cùng client"""
    from gradio_client import handle_file
    c = client(TRELLIS); start(c)
    c.predict(api_name='/lambda_1')
    pre = c.predict(images=[{'image': handle_file(p), 'caption': None} for p in imgs], api_name='/preprocess_images')
    paths = [path_of(g) for g in pre]
    generate(c, paths[0], paths, seed, algo, tex, simplify, out)


def retry(tries: int, fn) -> None:
    for n in range(tries):
        try:
            return fn()
        except Exception as e:
            print(time.strftime('%H:%M'), f'lần {n + 1}/{tries}:', safe(e)[:200], '(có token)' if token() else '(chưa có token)', flush=True)
            if n + 1 < tries:
                time.sleep(600)
    sys.exit(1)


# ---------- obj ----------

def to_obj(glb: str, out_dir: str, height: float = 1.8) -> None:
    import numpy as np, trimesh
    from trimesh.exchange.obj import export_obj
    scene = trimesh.load(glb, force='scene')
    mesh = scene.to_geometry() if hasattr(scene, 'to_geometry') else scene.dump(concatenate=True)
    lo, hi = mesh.bounds
    mesh.apply_translation([-(lo[0] + hi[0]) / 2, -lo[1], -(lo[2] + hi[2]) / 2])
    mesh.apply_scale(height / max(1e-6, hi[1] - lo[1]))
    name = Path(glb).stem
    d = Path(out_dir); d.mkdir(parents=True, exist_ok=True)
    text, files = export_obj(mesh, include_normals=True, include_texture=True, return_texture=True, mtl_name=f'{name}.mtl')
    # Texture đặt theo tên model (trimesh đặt material_0.png), sửa cả tham chiếu trong MTL
    pngs = [f for f in files if not f.endswith('.mtl')]
    for i, f in enumerate(pngs):
        g = f'{name}{Path(f).suffix}' if len(pngs) == 1 else f'{name}_{i}{Path(f).suffix}'
        files[g] = files.pop(f)
        for m in [k for k in files if k.endswith('.mtl')]:
            files[m] = files[m].replace(f.encode(), g.encode())
    (d / f'{name}.obj').write_text(text, encoding='utf-8')
    for fn, data in files.items():
        (d / fn).write_bytes(data)
    with zipfile.ZipFile(d / f'{name}.zip', 'w', zipfile.ZIP_DEFLATED) as z:
        z.write(d / f'{name}.obj', f'{name}.obj')
        for fn in files:
            z.write(d / fn, fn)
    lo, hi = mesh.bounds
    print(f'OBJ: {d / (name + ".obj")} ({len(mesh.faces)} tam giác, {len(mesh.vertices)} đỉnh, cao {hi[1] - lo[1]:.2f},'
          f' texture: {", ".join(f for f in files if not f.endswith(".mtl")) or "không có"})')
    print(f'Tải lên Mixamo: {d / (name + ".zip")}')


# ---------- concept ----------

def concept(out: str, prompt: str, seed: int = 0) -> None:
    r, _ = client('black-forest-labs/FLUX.1-schnell').predict(prompt=prompt, seed=seed, randomize_seed=False, width=1024, height=1024, num_inference_steps=4, api_name='/infer')
    from PIL import Image
    Path(out).parent.mkdir(parents=True, exist_ok=True)
    Image.open(path_of(r)).convert('RGB').save(out)  # FLUX trả WebP; lưu đúng định dạng theo đuôi file
    print('Ảnh concept:', out)


def main() -> None:
    spec = {'seed': int, 'tex': int, 'simplify': float, 'tries': int, 'algo': str, 'height': float, 'size': int, 'matte': str}
    a, o = opts(sys.argv[1:], spec)
    seed, tex, simplify = o.get('seed', 1), o.get('tex', 1024), o.get('simplify', 0.95)
    if a[:1] == ['api']:
        return api()
    if len(a) == 7 and a[0] == 'cut':
        return cut(a[1], a[2], tuple(int(v) for v in a[3:7]), o.get('size', 1024), o.get('matte', 'rembg'))
    if len(a) >= 3 and a[0] == 'model':
        tries = int(a[3]) if len(a) > 3 else o.get('tries', 1)
        return retry(tries, lambda: model(a[1], a[2], seed, tex, simplify))
    if len(a) >= 4 and a[0] == 'model-multi':
        return retry(o.get('tries', 1), lambda: model_multi(a[2:], a[1], seed, o.get('algo', 'stochastic'), tex, simplify))
    if len(a) == 3 and a[0] == 'obj':
        return to_obj(a[1], a[2], o.get('height', 1.8))
    if len(a) >= 3 and a[0] == 'concept':
        return concept(a[1], a[2], int(a[3]) if len(a) > 3 else 0)
    print(__doc__)
    sys.exit(2)


if __name__ == '__main__':
    main()
