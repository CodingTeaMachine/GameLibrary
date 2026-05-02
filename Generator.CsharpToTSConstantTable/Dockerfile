FROM mcr.microsoft.com/dotnet/runtime:10.0 AS base
WORKDIR /app

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["Generator.CsharpToTSConstantTable/Generator.CsharpToTSConstantTable.csproj", "Generator.CsharpToTSConstantTable/"]
RUN dotnet restore "Generator.CsharpToTSConstantTable/Generator.CsharpToTSConstantTable.csproj"
COPY . .
WORKDIR "/src/Generator.CsharpToTSConstantTable"
RUN dotnet build "./Generator.CsharpToTSConstantTable.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./Generator.CsharpToTSConstantTable.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Generator.CsharpToTSConstantTable.dll"]
