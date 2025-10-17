#See https://aka.ms/containerfastmode to understand how Visual Studio uses this Dockerfile to build your images for faster debugging.
# docker build -t experteammx/api_tracking:latest -f ./ExpressApiTracking/Dockerfile .
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["ExpressApiTracking/ExpressApiTracking.csproj", "ExpressApiTracking/"]
COPY ["CliApiTracking/CliApiTracking.csproj", "CliApiTracking/"]

RUN dotnet restore "ExpressApiTracking/ExpressApiTracking.csproj"
RUN dotnet restore "CliApiTracking/CliApiTracking.csproj"
COPY . .
WORKDIR "/src/ExpressApiTracking"
RUN dotnet build "./ExpressApiTracking.csproj" -c $BUILD_CONFIGURATION -o /app/build
WORKDIR "/src/CliApiTracking"
RUN dotnet build "./CliApiTracking.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
# Publicar la aplicación web
WORKDIR "/src/ExpressApiTracking"
RUN dotnet publish "./ExpressApiTracking.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# Publicar el CLI
WORKDIR "/src/CliApiTracking"
RUN dotnet publish "./CliApiTracking.csproj" -c $BUILD_CONFIGURATION -o /app/publish/cli /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .

RUN echo '#!/bin/bash\ndotnet /app/cli/CliApiTracking.dll "$@"' > /usr/local/bin/apitracking \
    && chmod +x /usr/local/bin/apitracking \
    && chmod +x start.sh

RUN echo '[openssl_init]\nssl_conf = ssl_sect\n\n[ssl_sect]\nsystem_default = system_default_sect\n\n[system_default_sect]\nCipherString = DEFAULT@SECLEVEL=2' >> /etc/ssl/openssl.cnf

RUN touch /var/log/app.log && chmod 777 /var/log/app.log
ENV ASPNETCORE_URLS="http://+:8080"
USER 1001
ENTRYPOINT ["dotnet", "ExpressApiTracking.dll"]
