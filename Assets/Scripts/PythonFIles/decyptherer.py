import argparse
import base64
import hashlib
import importlib
import json
from pathlib import Path


ENCRYPTION_PASSWORD = "IDKPassword"
IV_SIZE = 16

# Set this to an encrypted .dat file path, Base64 string, or hexadecimal string.
INPUT_PATH = r"Chunk_3_7.dat"
OUTPUT_PATH = r"output.json"


def generate_key(password: str) -> bytes:
    """Generate the 256-bit AES key used by StaticObjectLoader."""
    return hashlib.sha256(password.encode("utf-8")).digest()


def decrypt_aes_cbc(encrypted_data: bytes, password: str = ENCRYPTION_PASSWORD) -> str:
    """Decrypt data in Unity format: [16-byte IV][AES-CBC ciphertext]."""
    if len(encrypted_data) <= IV_SIZE:
        raise ValueError("Encrypted data is too short; it must contain a 16-byte IV and ciphertext.")

    iv = encrypted_data[:IV_SIZE]
    ciphertext = encrypted_data[IV_SIZE:]

    if len(ciphertext) % 16 != 0:
        raise ValueError("Ciphertext length is invalid for AES-CBC.")

    key = generate_key(password)

    try:
        crypto_aes = importlib.import_module("Crypto.Cipher.AES")
        cipher = crypto_aes.new(key, crypto_aes.MODE_CBC, iv)
        padded_plaintext = cipher.decrypt(ciphertext)

        padding_length = padded_plaintext[-1]
        if padding_length < 1 or padding_length > 16:
            raise ValueError("Invalid PKCS#7 padding.")
        if padded_plaintext[-padding_length:] != bytes([padding_length]) * padding_length:
            raise ValueError("Invalid PKCS#7 padding.")
        plaintext = padded_plaintext[:-padding_length]
    except ModuleNotFoundError:
        try:
            cipher_module = importlib.import_module("cryptography.hazmat.primitives.ciphers")
            padding_module = importlib.import_module("cryptography.hazmat.primitives.padding")

            cipher = cipher_module.Cipher(
                cipher_module.algorithms.AES(key),
                cipher_module.modes.CBC(iv),
            ).decryptor()
            padded_plaintext = cipher.update(ciphertext) + cipher.finalize()

            unpadder = padding_module.PKCS7(128).unpadder()
            plaintext = unpadder.update(padded_plaintext) + unpadder.finalize()
        except ModuleNotFoundError as exc:
            raise ImportError(
                "Install pycryptodome ('pip install pycryptodome') or "
                "cryptography ('pip install cryptography')."
            ) from exc
        except ValueError as exc:
            raise ValueError("Invalid PKCS#7 padding.") from exc

    try:
        return plaintext.decode("utf-8")
    except UnicodeDecodeError as exc:
        raise ValueError("Decrypted data is not valid UTF-8.") from exc


def read_encrypted_input(input_string: str) -> bytes:
    """
    Accept a path to an encrypted .dat file, a Base64 string, or a hexadecimal string.
    """
    value = input_string.strip()
    input_path = Path(value)

    if input_path.is_file():
        return input_path.read_bytes()

    if value.lower().startswith("0x"):
        value = value[2:].strip()

    try:
        return bytes.fromhex(value)
    except ValueError:
        try:
            return base64.b64decode(value, validate=True)
        except Exception as exc:
            raise ValueError(
                "Input must be an existing file path, a Base64 string, or a hexadecimal string."
            ) from exc


def decrypt_to_json(input_string: str, output_file: str | None = None) -> Path:
    """Decrypt an input string/file and write the decrypted JSON to disk."""
    encrypted_data = read_encrypted_input(input_string)
    plaintext = decrypt_aes_cbc(encrypted_data)

    data = json.loads(plaintext)

    if output_file:
        output_path = Path(output_file)
    else:
        input_path = Path(input_string.strip())
        output_path = input_path.with_suffix(".json") if input_path.is_file() else Path("decrypted.json")

    output_path.parent.mkdir(parents=True, exist_ok=True)
    output_path.write_text(
        json.dumps(data, indent=2, ensure_ascii=False) + "\n",
        encoding="utf-8",
    )
    return output_path


def main() -> None:
    parser = argparse.ArgumentParser(
        description="Decrypt a StaticObjectLoader .dat file and write its JSON data."
    )
    parser.add_argument("input", nargs="?", help="Optional override for the INPUT_PATH variable")
    parser.add_argument("-o", "--output", help="Optional override for the OUTPUT_PATH variable")
    args = parser.parse_args()

    input_string = args.input if args.input else INPUT_PATH
    output_string = args.output if args.output else OUTPUT_PATH

    if not input_string:
        parser.exit(1, "Error: Set INPUT_PATH at the top of decyptherer.py or pass an input argument.\n")

    try:
        output_path = decrypt_to_json(input_string, output_string or None)
        print(f"Decrypted JSON written to: {output_path}")
    except (ValueError, json.JSONDecodeError, FileNotFoundError, ImportError) as exc:
        parser.exit(1, f"Error: {exc}\n")


# Run with INPUT_PATH and OUTPUT_PATH set at the top of this file.
if __name__ == "__main__":
    main()
