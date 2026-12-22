#!/bin/sh
# Gives every new file in the packages a Unity .meta file. Existing ones are never changed, because Unity finds files by their ids.
cd "$(dirname "$0")/.." || exit 1
find src adapters -name package.json | while read -r package; do
  folder=$(dirname "$package")
  find "$folder" -mindepth 1 ! -name '*.meta' ! -name .DS_Store | while read -r path; do
    [ -e "$path.meta" ] && continue
    id=$(od -An -N16 -tx1 /dev/urandom | tr -d ' \n')
    case "$path" in
      *.cs) importer=MonoImporter ;;
      *.asmdef) importer=AssemblyDefinitionImporter ;;
      */package.json) importer=PackageManifestImporter ;;
      *.md) importer=TextScriptImporter ;;
      *) importer=DefaultImporter ;;
    esac
    {
      echo "fileFormatVersion: 2"
      echo "guid: $id"
      [ -d "$path" ] && echo "folderAsset: yes"
      echo "$importer:"
      echo "  externalObjects: {}"
      echo "  userData: "
      echo "  assetBundleName: "
      echo "  assetBundleVariant: "
    } > "$path.meta"
    echo "$path.meta"
  done
done
