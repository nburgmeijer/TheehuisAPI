# syntax=docker/dockerfile:1
# Build with the host SDK; publish native dependencies for the target CPU.
FROM --platform=$BUILDPLATFORM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG TARGETARCH
WORKDIR /src
COPY test_api_theehuis/test_api_theehuis.csproj test_api_theehuis/
RUN dotnet restore test_api_theehuis/test_api_theehuis.csproj -a $TARGETARCH
COPY test_api_theehuis/ test_api_theehuis/
RUN dotnet publish test_api_theehuis/test_api_theehuis.csproj \
    -c Release -a $TARGETARCH --no-restore --self-contained false \
    -p:UseAppHost=false -o /out

# Docker selects the runtime image for --platform (arm64 or amd64).
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
ENV ASPNETCORE_HTTP_PORTS=8080 \
    ASPNETCORE_ENVIRONMENT=Production \
    ConnectionStrings__DefaultConnection="Data Source=/data/theehuis.db"
RUN mkdir /data && chown app:app /data
COPY --from=build /out/ ./
USER $APP_UID
EXPOSE 8080
ENTRYPOINT ["dotnet", "test_api_theehuis.dll"]
