#! /bin/sh

set -e  # Exit on error

# Navigate to Backend and start it
echo "Starting Backend..."
docker compose -f Backend/compose.yaml up -d

# Navigate to Frontend and start it
echo "Starting Frontend..."
docker compose -f Frontend/compose.yaml up -d

echo "All services are up!"