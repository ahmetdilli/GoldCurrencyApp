ARG P1=mcr
ARG P2=microsoft
ARG P3=com
ARG VERSION=9.0

# Build aþamasý
FROM ${P1}.${P2}.${P3}/dotnet/sdk:${VERSION} AS build
WORKDIR /src

# Tüm projeyi kopyala (alt klasörler dahil)
COPY . .

# Bulunan ilk .csproj dosyasýný restore et ve yayýnla
RUN dotnet restore $(find . -name "*.csproj" | head -n 1)
RUN dotnet publish $(find . -name "*.csproj" | head -n 1) -c Release -o /app/publish /p:UseAppHost=false

# Çalýþtýrma (Runtime) aþamasý
FROM ${P1}.${P2}.${P3}/dotnet/aspnet:${VERSION} AS final
WORKDIR /app
COPY --from=build /app/publish .

# Render'ýn atadýðý dinamik portu dinlemesi için
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

# Klasördeki ana .dll dosyasýný otomatik bularak çalýþtýr
ENTRYPOINT ["sh", "-c", "dotnet $(ls *.dll | grep -vE '^(Microsoft|System|Swashbuckle|Scalar|Newtonsoft|Humanizer|Mono)' | head -n 1)"]
