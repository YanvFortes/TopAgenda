# -------- BUILD --------
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

COPY BarbaAgenda.API/BarbaAgenda.API.csproj BarbaAgenda.API/
COPY BarbaAgenda.BLL/BarbaAgenda.BLL.csproj BarbaAgenda.BLL/
COPY BarbaAgenda.DAL/BarbaAgenda.DAL.csproj BarbaAgenda.DAL/
COPY BarbaAgenda.DAO/BarbaAgenda.DAO.csproj BarbaAgenda.DAO/
COPY BarbaAgenda.DTO/BarbaAgenda.DTO.csproj BarbaAgenda.DTO/
RUN dotnet restore BarbaAgenda.API/BarbaAgenda.API.csproj

COPY . .
WORKDIR /src/BarbaAgenda.API
RUN dotnet publish -c Release -o /app/publish /p:UseAppHost=false

# -------- RUNTIME --------
FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app

# dependências do Chromium
RUN apt-get update && apt-get install -y \
    chromium \
    fonts-liberation \
    libappindicator3-1 \
    libasound2 \
    libatk-bridge2.0-0 \
    libatk1.0-0 \
    libcairo2 \
    libcups2 \
    libdbus-1-3 \
    libexpat1 \
    libfontconfig1 \
    libgbm1 \
    libgcc1 \
    libglib2.0-0 \
    libgtk-3-0 \
    libnspr4 \
    libnss3 \
    libpango-1.0-0 \
    libpangocairo-1.0-0 \
    libstdc++6 \
    libx11-6 \
    libx11-xcb1 \
    libxcb1 \
    libxcomposite1 \
    libxcursor1 \
    libxdamage1 \
    libxext6 \
    libxfixes3 \
    libxi6 \
    libxrandr2 \
    libxrender1 \
    libxss1 \
    libxtst6 \
    ca-certificates \
    fonts-freefont-ttf \
    --no-install-recommends \
    && rm -rf /var/lib/apt/lists/*

ENV PUPPETEER_EXECUTABLE_PATH=/usr/bin/chromium

COPY --from=build /app/publish .
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "BarbaAgenda.API.dll"]