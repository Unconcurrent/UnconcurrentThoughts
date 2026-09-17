#!/usr/bin/env bash
set -euo pipefail
work=${1:?Usage: run-mongodb.sh /tmp/fresh-mongodb-directory}
case "$work" in /tmp/*) ;; *) echo 'Use a fresh directory under /tmp.' >&2; exit 1;; esac
mkdir "$work"
mkdir "$work/bin" "$work/data" "$work/home"
curl -fL https://fastdl.mongodb.org/linux/mongodb-linux-x86_64-ubuntu2404-8.3.11.tgz -o "$work/server.tgz"
tar -xzf "$work/server.tgz" -C "$work/bin" --strip-components=2 --wildcards '*/bin/mongod'
exec bwrap --ro-bind / / --tmpfs /tmp --bind "$work" "$work" \
  --proc /proc --dev /dev --unshare-pid --unshare-ipc --die-with-parent \
  --setenv HOME "$work/home" --chdir "$work" \
  "$work/bin/mongod" --dbpath "$work/data" --bind_ip 127.0.0.1 --port 27028 \
  --replSet benchmark --oplogSize 128 --wiredTigerCacheSizeGB 4 --logpath "$work/mongod.log"
