#!/bin/bash
cd "$(dirname "$0")" || exit 1
lsof -ti tcp:5050 -sTCP:LISTEN | xargs kill 2>/dev/null
sleep 1
(for i in $(seq 1 60); do curl -s -o /dev/null http://localhost:5050 && { open http://localhost:5050; break; }; sleep 1; done) &
dotnet run --urls http://localhost:5050
