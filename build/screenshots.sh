#!/usr/bin/env bash
# Rigenera gli screenshot del README (docs/screenshots/*.png) su un display virtuale.
# Richiede: Xvfb, xdotool, ImageMagick (import). I PDF di esempio stanno in
# docs/screenshots/samples/.
set -euo pipefail

ROOT="$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)"
DOCS="$ROOT/docs/screenshots"
DISPLAY_NUM=":97"
APP=(dotnet run --project "$ROOT/src/FinePdf.App" -c Release)

command -v Xvfb    >/dev/null || { echo "manca Xvfb";   exit 1; }
command -v xdotool >/dev/null || { echo "manca xdotool"; exit 1; }
command -v import  >/dev/null || { echo "manca ImageMagick (import)"; exit 1; }

cleanup() { pkill -f FinePdf.App 2>/dev/null || true; pkill -f "Xvfb $DISPLAY_NUM" 2>/dev/null || true; }
trap cleanup EXIT

Xvfb "$DISPLAY_NUM" -screen 0 1400x950x24 >/dev/null 2>&1 &
sleep 2
export DISPLAY="$DISPLAY_NUM"

# Senza window manager la finestra sta a (10,10): ritaglio di conseguenza.
CROP="1160x680+10+10"
shot() { import -window root "$1"; convert "$1" -crop "$CROP" +repage "$1"; }

# HOME isolato: non tocca (né cancella) le impostazioni reali in ~/.config/FinePdf.
export NUGET_PACKAGES="${NUGET_PACKAGES:-$HOME/.nuget/packages}"   # la cache NuGet resta quella reale
FAKE_HOME="$(mktemp -d)"
trap 'cleanup; find "$FAKE_HOME" -mindepth 1 -delete; rmdir "$FAKE_HOME"' EXIT

cd "$DOCS/samples"
HOME="$FAKE_HOME" DOTNET_CLI_HOME="$FAKE_HOME" "${APP[@]}" >/tmp/finepdf-screenshots.log 2>&1 &
sleep 14

# Le schede sono "PDF da stampante" (prima) e "Cartella di lavoro": passa alla seconda,
# poi doppio click su relazione.pdf (3ª voce).
xdotool mousemove 124 181 click 1
sleep 2
xdotool mousemove 85 375 click --repeat 2 --delay 70 1
sleep 5
# nasconde l'avviso "limitazioni note" (riporta la toolbar alla posizione di base)
xdotool mousemove 1121 119 click 1
sleep 1
xdotool mousemove 1250 800
sleep 2
shot "$DOCS/overview.png"

# "Tutti" + "2-up" (auto-rotazione)
xdotool mousemove 916 153 click 1
sleep 1
xdotool mousemove 594 153 click 1
sleep 4
xdotool mousemove 1250 800
sleep 2
shot "$DOCS/nup.png"

echo "Screenshot aggiornati in $DOCS/"
