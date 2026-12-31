from pathlib import Path

import numpy as np

INPUT_FILE = r"Assets/StreamingAssets/Map/venusMapMod_4_8.raw"

RAW_WIDTH = 257
RAW_HEIGHT = 257

RAW_DATA_TYPE = "<u2"

HEIGHT_SCALE = 1.0 / 65535.0
HEIGHT_OFFSET = 0.0

HEIGHT_MIN = 0.0
HEIGHT_MAX = 1.0

FLIP_VERTICAL = True

OUTPUT_WIDTH = 4096
OUTPUT_HEIGHT = 4096

# ============================================================
# END OF SETTINGS
# ============================================================


def resize_bilinear(source, new_width, new_height):

    old_height, old_width = source.shape

    if old_width == new_width and old_height == new_height:
        return source.astype(np.float32)

    x = np.linspace(0, old_width - 1, new_width)
    y = np.linspace(0, old_height - 1, new_height)

    x0 = np.floor(x).astype(np.int32)
    y0 = np.floor(y).astype(np.int32)

    x1 = np.minimum(x0 + 1, old_width - 1)
    y1 = np.minimum(y0 + 1, old_height - 1)

    wx = (x - x0)[None, :]
    wy = (y - y0)[:, None]

    top_left = source[y0[:, None], x0[None, :]]
    top_right = source[y0[:, None], x1[None, :]]
    bottom_left = source[y1[:, None], x0[None, :]]
    bottom_right = source[y1[:, None], x1[None, :]]

    top = top_left * (1 - wx) + top_right * wx
    bottom = bottom_left * (1 - wx) + bottom_right * wx

    result = top * (1 - wy) + bottom * wy

    return result.astype(np.float32)


def convert_raw_to_exr():

    input_path = Path(INPUT_FILE)

    if not input_path.is_file():
        raise FileNotFoundError(f"RAW file not found: {input_path}")

    if HEIGHT_MAX <= HEIGHT_MIN:
        raise ValueError("HEIGHT_MAX must be greater than HEIGHT_MIN.")

    script_directory = Path(__file__).resolve().parent
    output_directory = script_directory / "DepthTextures"
    output_directory.mkdir(parents=True, exist_ok=True)

    output_path = output_directory / (input_path.stem + ".exr")

    raw = np.fromfile(input_path, dtype=np.dtype(RAW_DATA_TYPE))

    expected_pixels = RAW_WIDTH * RAW_HEIGHT

    if raw.size != expected_pixels:
        raise ValueError(
            f"Unexpected RAW file size.\n"
            f"Expected {expected_pixels} pixels, "
            f"but found {raw.size}.\n"
            f"Check RAW_WIDTH, RAW_HEIGHT and RAW_DATA_TYPE."
        )

    heightmap = raw.reshape((RAW_HEIGHT, RAW_WIDTH)).astype(np.float32)

    if FLIP_VERTICAL:
        heightmap = np.flipud(heightmap)

    heightmap = heightmap * HEIGHT_SCALE + HEIGHT_OFFSET

    heightmap = (heightmap - HEIGHT_MIN) / (HEIGHT_MAX - HEIGHT_MIN)

    heightmap = np.clip(heightmap, 0.0, 1.0)

    heightmap = resize_bilinear(
        heightmap,
        OUTPUT_WIDTH,
        OUTPUT_HEIGHT
    )
    heightmap = np.clip(heightmap, 0.0, 1.0)

    heightmap_16 = np.round(heightmap * 65535).astype("<u2")

    heightmap_16.tofile(output_path.with_suffix(".bytes"))

    print("Conversion complete.")
    print(f"Output: {output_path}")
    print(f"Texture size: {OUTPUT_WIDTH} x {OUTPUT_HEIGHT}")
    print("Format: EXR, single-channel, 32-bit float")


if __name__ == "__main__":
    convert_raw_to_exr()