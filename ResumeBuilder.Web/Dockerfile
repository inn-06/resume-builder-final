# Этап 1: Сборка приложения
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src

# Копируем только csproj файл для кэширования слоев
COPY ["ResumeBuilder.Web.csproj", "./"]
RUN dotnet restore "ResumeBuilder.Web.csproj"

# Копируем весь исходный код
COPY . .

# Собираем и публикуем приложение
RUN dotnet publish "ResumeBuilder.Web.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Этап 2: Финальный образ для запуска
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS final
WORKDIR /app
COPY --from=build /app/publish .

# Указываем, что приложение слушает порт 8080
EXPOSE 8080

# Команда запуска
ENTRYPOINT ["dotnet", "ResumeBuilder.Web.dll"]