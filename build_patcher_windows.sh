#!/usr/bin/env bash
set -e

SHOW_BUILD_LOG="${SHOW_BUILD_LOG:-0}"
for arg in "$@"; do
    case "$arg" in
        -v|--verbose|--log|--show-log) SHOW_BUILD_LOG=1 ;;
    esac
done
DOTNET_VERBOSITY="minimal"
if [ "$SHOW_BUILD_LOG" = "1" ]; then
    DOTNET_VERBOSITY="normal"
fi

SCRIPT_DIR="$(cd "$(dirname "${BASH_SOURCE[0]}")" && pwd)"
PROJECT_ROOT="$(cd "$SCRIPT_DIR/../.." && pwd)"
cd "$SCRIPT_DIR"

if command -v dotnet &> /dev/null; then
    DOTNET_BIN="dotnet"
elif [ -x "$HOME/.dotnet/dotnet" ]; then
    DOTNET_BIN="$HOME/.dotnet/dotnet"
else
    echo "Error: No se encontró dotnet en PATH ni en ~/.dotnet/dotnet"
    exit 1
fi

PATCHES_DIR="$PROJECT_ROOT/src/patches"
if [ ! -d "$PATCHES_DIR" ] && [ -d "$PROJECT_ROOT/patches" ]; then
    PATCHES_DIR="$PROJECT_ROOT/patches"
fi

echo "=== Generando payload cifrado para el parcheador ==="
python3 "$PATCHES_DIR/encrypt_patch.py"

echo "=== Compilando y publicando AATrilogyPatcher.exe (Windows Single File) ==="
cd PWTrilogyPatcher.Desktop
"$DOTNET_BIN" publish -c Release -r win-x86 -v "$DOTNET_VERBOSITY" /p:PublishSingleFile=true /p:IncludeNativeLibrariesForSelfExtract=true /p:PWAAT_UPDATE_URL="${PWAAT_UPDATE_URL:-}" --output "bin/Publish/net8.0-windows"
cp -v "bin/Publish/net8.0-windows/PWTrilogyPatcher.Desktop.exe" "bin/Publish/net8.0-windows/AATrilogyPatcher.exe"

# Copiar a la carpeta de distribución patches/
if [ -d "$PATCHES_DIR" ]; then
    cp -v "bin/Publish/net8.0-windows/AATrilogyPatcher.exe" "$PATCHES_DIR/AATrilogyPatcher.exe"
fi

echo "=== Publicación completada con éxito: $SCRIPT_DIR/PWTrilogyPatcher.Desktop/bin/Publish/net8.0-windows/AATrilogyPatcher.exe ==="
