#See https://aka.ms/containerfastmode to understand how Visual Studio uses this Dockerfile to build your images for faster debugging.
FROM microsoft-docker.artifactory.dhl.com/dotnet/aspnet:8.0
WORKDIR /app
EXPOSE 8080
COPY app/publish .

RUN echo '#!/bin/bash\ndotnet /app/cli/CliApiTracking.dll "$@"' > /usr/local/bin/apitracking \
    && chmod +x /usr/local/bin/apitracking \
    && chmod +x start.sh

RUN echo '[openssl_init]\nssl_conf = ssl_sect\n\n[ssl_sect]\nsystem_default = system_default_sect\n\n[system_default_sect]\nCipherString = DEFAULT@SECLEVEL=2' >> /etc/ssl/openssl.cnf

RUN touch /var/log/app.log && chmod 777 /var/log/app.log
ENV ASPNETCORE_URLS="http://+:8080"
USER 1001
ENTRYPOINT ["dotnet", "ExpressApiTracking.dll"]
