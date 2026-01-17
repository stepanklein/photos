FROM mcr.microsoft.com/dotnet/sdk:10.0-alpine AS build
WORKDIR /src


COPY . .

RUN dotnet restore Photos.Host/Photos.Host.csproj


RUN dotnet publish Photos.Host/Photos.Host.csproj \
    -c Release \
    -o /app/publish \
    --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0-alpine
WORKDIR /app

RUN apk add --no-cache \
    krb5-libs \
    fontconfig \
    freetype \
    libpng \
    libjpeg-turbo

RUN addgroup -S appgroup && adduser -S appuser -G appgroup
USER appuser

COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "Photos.Host.dll"]
