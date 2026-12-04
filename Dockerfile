# Build

ARG RELEASE_FLAGS = Release -r win-x64
ARG BUILD_FLAGS   =  --self-contained true --no-restore -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

WORKDIR /src

COPY ptml_app.slx ./
COPY ./PTML .

RUN dotnet restore
RUN dotnet publish ./PTML/PTML.Src/PTML.Src.fsproj -c ${RELEASE_FLAGS} ${BUILD_FLAGS} -o ./build

# Runtime
FROM mcr.microsoft.com/dotnet/runtime:10.0 AS final

WORKDIR /app

COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "FSharpService.dll"]
