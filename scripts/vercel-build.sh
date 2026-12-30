#!/usr/bin/env bash
set -euo pipefail

: "${SUPABASE_URL:?Configure SUPABASE_URL in Vercel project environment variables}"
: "${SUPABASE_ANON_KEY:?Configure SUPABASE_ANON_KEY in Vercel project environment variables}"

node -e 'const fs = require("fs"); const value = { url: process.env.SUPABASE_URL, anonKey: process.env.SUPABASE_ANON_KEY }; fs.writeFileSync("wwwroot/supabase-config.js", "window.caliSupabaseConfig = " + JSON.stringify(value) + ";\n");'

curl -fsSL https://dot.net/v1/dotnet-install.sh -o /tmp/dotnet-install.sh
bash /tmp/dotnet-install.sh --channel 8.0 --install-dir /tmp/dotnet
rm -rf publish
/tmp/dotnet/dotnet publish CalisteniaLab.csproj --configuration Release --output publish
