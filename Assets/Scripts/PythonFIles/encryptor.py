import argparse
import hashlib
import importlib
import json
import os
from pathlib import Path


ENCRYPTION_PASSWORD = "IDKPassword"
IV_SIZE = 16

# Set these directly to encrypt a JSON file without command-line arguments.
JSON_INPUT_PATH = r"output.json"
ENCRYPTED_OUTPUT_PATH = r"Chunk_3_7.dat"


def generate_key(password: str) -> bytes:
    """Generate the same 256-bit AES key used by StaticObjectLoader."""
    return hashlib.sha256(password.encode("utf-8")).digest()


def encrypt_json_bytes(plain_bytes: bytes, password: str = ENCRYPTION_PASSWORD) -> bytes:
    """Encrypt with AES-256-CBC and prefix the ciphertext with a random IV."""
    iv = os.urandom(IV_SIZE)
    key = generate_key(password)

    try:
        crypto_aes = importlib.import_module("Crypto.Cipher.AES")
        pad_length = IV_SIZE - (len(plain_bytes) % IV_SIZE)
        padded_plaintext = plain_bytes + bytes([pad_length]) * pad_length
        cipher = crypto_aes.new(key, crypto_aes.MODE_CBC, iv)
        ciphertext = cipher.encrypt(padded_plaintext)
    except ModuleNotFoundError:
        try:
            cipher_module = importlib.import_module("cryptography.hazmat.primitives.ciphers")
            padding_module = importlib.import_module("cryptography.hazmat.primitives.padding")

            padder = padding_module.PKCS7(128).padder()
            padded_plaintext = padder.update(plain_bytes) + padder.finalize()

            cipher = cipher_module.Cipher(
                cipher_module.algorithms.AES(key),
                cipher_module.modes.CBC(iv),
            ).encryptor()
            ciphertext = cipher.update(padded_plaintext) + cipher.finalize()
        except ModuleNotFoundError as exc:
            raise ImportError(
                "Install pycryptodome ('pip install pycryptodome') or "
                "cryptography ('pip install cryptography')."
            ) from exc

    return iv + ciphertext


def encrypt_json_file(input_path: str, output_path: str | None = None) -> Path:
    """Read a JSON file, validate it, encrypt it, and save it under a chosen name."""
    source_path = Path(input_path)
    if not source_path.is_file():
        raise FileNotFoundError(f"JSON file not found: {source_path}")

    json_bytes = source_path.read_bytes()

    try:
        json.loads(json_bytes.decode("utf-8"))
    except (UnicodeDecodeError, json.JSONDecodeError) as exc:
        raise ValueError(f"The input is not valid UTF-8 JSON: {source_path}") from exc

    if output_path:
        destination_path = Path(output_path)
    else:
        destination_path = source_path.with_suffix(".dat")

    destination_path.parent.mkdir(parents=True, exist_ok=True)
    destination_path.write_bytes(encrypt_json_bytes(json_bytes))
    return destination_path


def main() -> None:
    parser = argparse.ArgumentParser(
        description="Encrypt a JSON file using StaticObjectLoader-compatible AES-256-CBC encryption."
    )
    parser.add_argument("input", nargs="?", help="Optional override for JSON_INPUT_PATH")
    parser.add_argument("-o", "--output", help="Optional override for ENCRYPTED_OUTPUT_PATH")
    args = parser.parse_args()

    input_path = args.input if args.input else JSON_INPUT_PATH
    output_path = args.output if args.output else ENCRYPTED_OUTPUT_PATH

    if not input_path:
        parser.exit(1, "Error: Set JSON_INPUT_PATH at the top of encryptor.py or pass an input argument.\n")

    try:
        destination_path = encrypt_json_file(input_path, output_path or None)
        print(f"Encrypted JSON written to: {destination_path}")
    except (ValueError, FileNotFoundError, ImportError, OSError) as exc:
        parser.exit(1, f"Error: {exc}\n")


if __name__ == "__main__":
    main()
