#!/bin/bash

# This script is used to refresh the NuGet packages in the project.
# It will try to fix any issues with the NuGet packages and restore them.
# References:
# - https://stackoverflow.com/a/68284740 : USER Yash GUpta
# - https://docs.microsoft.com/en-us/nuget/consume-packages/managing-the-nuget-cache
# - https://docs.microsoft.com/en-us/nuget/consume-packages/managing-nuget-configurations

# Try clearing the NuGet cache
echo "Clearing NuGet cache..."
dotnet nuget locals all --clear

# Delete NuGet.config if it exists
cd C:\Users\%USERNAME%\AppData\Roaming\NuGet
if [ -f "NuGet.config" ]; then
    echo "Deleting NuGet.config..."
    rm NuGet.config
else
    echo "NuGet.config not found, skipping deletion."
fi

# Try restoring the NuGet packages
echo "Restoring NuGet packages..."
dotnet restore