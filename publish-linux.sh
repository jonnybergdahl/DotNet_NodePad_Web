#!/bin/bash
set -e

# ------------------------------
# Publish .NET Web App for Linux
# ------------------------------

# Configuration
PROJECT_FILE="src/Bergdahl.NodePad.WebApp/Bergdahl.NodePad.WebApp.csproj"     # Change to your project file
OUTPUT_DIR="./publish"             # Output folder
RUNTIME="${1:-linux-x64}"          # linux-x64 for PCs and VMs; pass linux-arm64 for a Raspberry Pi or other ARM board
CONFIGURATION="Release"

echo "🚀 Publishing $PROJECT_FILE for Linux ($RUNTIME)..."

# Clean previous build
dotnet clean "$PROJECT_FILE" -c "$CONFIGURATION"

# Publish
dotnet publish "$PROJECT_FILE" \
    -c "$CONFIGURATION" \
    -r "$RUNTIME" \
    --self-contained true \
    -o "$OUTPUT_DIR"

echo ""
echo "✅ Publish complete!"
echo "📂 Output folder: $OUTPUT_DIR"
echo "▶️ To run on Linux, from inside the output folder:"
echo "   ASPNETCORE_URLS=http://0.0.0.0:5000 ./$(basename "${PROJECT_FILE%.*}")"
