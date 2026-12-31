#!/usr/bin/env bash
# Downloads the OASIS UBL 2.1 distribution and extracts what the generator reads into tools/schemas (not committed):
#   tools/schemas/ubl-2.1            the schemas with their documentation (xsd/)
#   tools/schemas/ubl-2.1-codelists  the genericode code lists (cl/gc)
# The schemas embedded in Xena.Ubl21 (Xena.Ubl21/Schemas) are the runtime schemas (xsdrt/) of the same distribution.
set -euo pipefail
cd "$(dirname "$0")"
url=https://docs.oasis-open.org/ubl/os-UBL-2.1/UBL-2.1.zip
sha256=60b80d76394a8a2add90723ecb8e0e2e9d826775de9749df37a72d60703f86ed
mkdir -p schemas
zip=schemas/UBL-2.1.zip
[ -f "$zip" ] || curl -fsSL -o "$zip" "$url"
echo "$sha256  $zip" | sha256sum -c -
rm -rf schemas/ubl-2.1 schemas/ubl-2.1-codelists schemas/tmp
mkdir schemas/tmp
unzip -q "$zip" 'xsd/*' 'cl/gc/*' -d schemas/tmp
mv schemas/tmp/xsd schemas/ubl-2.1
mv schemas/tmp/cl/gc schemas/ubl-2.1-codelists
# The lists of port codes by function are subsets of PortCode-2.1.gc (its function columns): not made separately
rm -f schemas/ubl-2.1-codelists/special-purpose/PortCode-2.1-*.gc
rm -rf schemas/tmp
