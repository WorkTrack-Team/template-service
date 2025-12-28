# Используем официальный образ .NET SDK для сборки
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# ARG для передачи GitHub токена
ARG GITHUB_TOKEN

# Копируем файлы конфигурации NuGet из Template
COPY ["WorkTrack.Template.New/Directory.Build.props", "./WorkTrack.Template.New/"]
COPY ["WorkTrack.Template.New/Directory.Packages.props", "./WorkTrack.Template.New/"]
COPY ["WorkTrack.Template.New/NuGet.config", "./WorkTrack.Template.New/"]

# Копируем файлы конфигурации NuGet из Identity (нужны для Identity.Contracts)
COPY ["WorkTrack.Identity.New/Directory.Build.props", "./WorkTrack.Identity.New/"]
COPY ["WorkTrack.Identity.New/Directory.Packages.props", "./WorkTrack.Identity.New/"]
COPY ["WorkTrack.Identity.New/NuGet.config", "./WorkTrack.Identity.New/"]

# Обновляем NuGet.config Identity для использования WorkTrack-Team
RUN if [ -f "WorkTrack.Identity.New/NuGet.config" ]; then \
        sed -i 's|https://nuget.pkg.github.com/WorkTrack/index.json|https://nuget.pkg.github.com/WorkTrack-Team/index.json|g' WorkTrack.Identity.New/NuGet.config || true; \
        sed -i 's|<add key="Username" value="WorkTrack"|<add key="Username" value="WorkTrack-Team"|g' WorkTrack.Identity.New/NuGet.config || true; \
    fi

# Копируем общие файлы конфигурации из корня (если есть)
COPY ["Directory.Build.props", "./"]
COPY ["Directory.Packages.props", "./"]

# Настраиваем аутентификацию для GitHub Packages
RUN if [ -n "$GITHUB_TOKEN" ]; then \
    echo "Configuring GitHub Packages authentication"; \
    dotnet nuget remove source "github" 2>/dev/null || true; \
    dotnet nuget add source "https://nuget.pkg.github.com/WorkTrack-Team/index.json" \
      --name "github" \
      --username "WorkTrack-Team" \
      --password "$GITHUB_TOKEN" \
      --store-password-in-clear-text || true; \
    dotnet nuget list source || true; \
    fi

# Копируем solution файл
COPY ["WorkTrack.Template.New/Template.sln", "./WorkTrack.Template.New/"]

# Копируем все .csproj файлы для восстановления зависимостей (используем точные пути)
COPY ["WorkTrack.Template.New/src/Template.Domain/Template.Domain.csproj", "./WorkTrack.Template.New/src/Template.Domain/"]
COPY ["WorkTrack.Template.New/src/Template.Contracts/Template.Contracts.csproj", "./WorkTrack.Template.New/src/Template.Contracts/"]
COPY ["WorkTrack.Template.New/src/Template.Application/Template.Application.csproj", "./WorkTrack.Template.New/src/Template.Application/"]
COPY ["WorkTrack.Template.New/src/Template.Infrastructure/Template.Infrastructure.csproj", "./WorkTrack.Template.New/src/Template.Infrastructure/"]
COPY ["WorkTrack.Template.New/src/Template.Api/Template.Api.csproj", "./WorkTrack.Template.New/src/Template.Api/"]

# Копируем Identity.Contracts (нужен для Template.Application)
COPY ["WorkTrack.Identity.New/src/Identity.Contracts/Identity.Contracts.csproj", "./WorkTrack.Identity.New/src/Identity.Contracts/"]

# Копируем Directory.Build.props и Directory.Packages.props в корень для Identity (нужно для централизованного управления версиями)
# MSBuild ищет эти файлы в родительских директориях от проекта
# Identity.Contracts находится в /src/WorkTrack.Identity.New/src/Identity.Contracts/
# MSBuild будет искать Directory.Packages.props в /src/WorkTrack.Identity.New/
COPY ["WorkTrack.Identity.New/Directory.Build.props", "./WorkTrack.Identity.New/"]
COPY ["WorkTrack.Identity.New/Directory.Packages.props", "./WorkTrack.Identity.New/"]

# Копируем весь исходный код Template
# ВАЖНО: Копируем в правильный путь, чтобы совпадал с WORKDIR
COPY ["WorkTrack.Template.New/src/", "./WorkTrack.Template.New/src/"]

# Копируем Identity.Contracts полностью (включая все файлы)
# ВАЖНО: Копируем ПОСЛЕ того, как Directory.Packages.props уже скопирован в WorkTrack.Identity.New/
COPY ["WorkTrack.Identity.New/src/Identity.Contracts/", "./WorkTrack.Identity.New/src/Identity.Contracts/"]

# Обновляем Directory.Build.props в корне WorkTrack.Identity.New, чтобы явно указать путь к Directory.Packages.props
# Это гарантирует, что MSBuild найдет версии пакетов для всех проектов Identity, включая Identity.Contracts
RUN echo "Updating Directory.Build.props for Identity to include CentralPackageVersionsFile..." && \
    if [ -f "/src/WorkTrack.Identity.New/Directory.Build.props" ] && [ -f "/src/WorkTrack.Identity.New/Directory.Packages.props" ]; then \
        # Добавляем свойство CentralPackageVersionsFile в существующий Directory.Build.props
        # Используем sed для добавления свойства после открывающего тега PropertyGroup
        sed -i '/<PropertyGroup>/a\    <CentralPackageVersionsFile Condition="\047$(CentralPackageVersionsFile)\047 == \047\047">$(MSBuildThisFileDirectory)Directory.Packages.props</CentralPackageVersionsFile>' /src/WorkTrack.Identity.New/Directory.Build.props && \
        echo "✓ Directory.Build.props updated with CentralPackageVersionsFile"; \
        # Также создаем Directory.Build.props в src/ для дополнительной гарантии
        printf '<Project>\n  <Import Project="$(MSBuildThisFileDirectory)../Directory.Build.props" Condition="Exists(\047$(MSBuildThisFileDirectory)../Directory.Build.props\047)" />\n  <PropertyGroup>\n    <CentralPackageVersionsFile Condition="\047$(CentralPackageVersionsFile)\047 == \047\047">$(MSBuildThisFileDirectory)../Directory.Packages.props</CentralPackageVersionsFile>\n  </PropertyGroup>\n</Project>\n' > /src/WorkTrack.Identity.New/src/Directory.Build.props && \
        echo "✓ Directory.Build.props created in src/"; \
    else \
        echo "ERROR: Directory.Build.props or Directory.Packages.props not found"; \
        exit 1; \
    fi

# Убеждаемся, что Directory.Packages.props находится в правильном месте для Identity.Contracts
# Identity.Contracts находится в /src/WorkTrack.Identity.New/src/Identity.Contracts/
# MSBuild ищет Directory.Packages.props в родительских директориях: /src/WorkTrack.Identity.New/
# Также копируем в корень /src/ для глобального доступа при восстановлении из других контекстов
RUN echo "Setting up Directory.Packages.props for Identity.Contracts..." && \
    if [ -f "/src/WorkTrack.Identity.New/Directory.Packages.props" ]; then \
        echo "✓ Directory.Packages.props found in /src/WorkTrack.Identity.New/"; \
        # Копируем также в корень /src/ для глобального доступа MSBuild
        cp /src/WorkTrack.Identity.New/Directory.Packages.props /src/Directory.Packages.props.identity && \
        cp /src/WorkTrack.Identity.New/Directory.Build.props /src/Directory.Build.props.identity && \
        echo "✓ Files also copied to /src/ for global MSBuild access"; \
    else \
        echo "✗ Directory.Packages.props NOT found, copying from current location..."; \
        if [ -f "./WorkTrack.Identity.New/Directory.Packages.props" ]; then \
            cp ./WorkTrack.Identity.New/Directory.Packages.props /src/WorkTrack.Identity.New/Directory.Packages.props && \
            cp ./WorkTrack.Identity.New/Directory.Build.props /src/WorkTrack.Identity.New/Directory.Build.props && \
            cp ./WorkTrack.Identity.New/Directory.Packages.props /src/Directory.Packages.props.identity && \
            cp ./WorkTrack.Identity.New/Directory.Build.props /src/Directory.Build.props.identity && \
            echo "✓ Files copied successfully"; \
        else \
            echo "ERROR: Cannot find Directory.Packages.props"; \
            exit 1; \
        fi; \
    fi

# Восстанавливаем и собираем Identity.Contracts отдельно из его собственного каталога
# Это гарантирует, что MSBuild найдет Directory.Packages.props в родительской директории
WORKDIR /src/WorkTrack.Identity.New/src/Identity.Contracts
RUN echo "=== Restoring Identity.Contracts ===" && \
    echo "Current directory: $(pwd)" && \
    echo "Checking for Directory.Packages.props in parent directories..." && \
    ls -la /src/WorkTrack.Identity.New/ | grep -E "(Directory|Packages)" && \
    echo "File exists: $([ -f /src/WorkTrack.Identity.New/Directory.Packages.props ] && echo 'YES' || echo 'NO')" && \
    dotnet restore Identity.Contracts.csproj \
        /p:CentralPackageVersionsFile=/src/WorkTrack.Identity.New/Directory.Packages.props && \
    echo "Building Identity.Contracts..." && \
    dotnet build Identity.Contracts.csproj -c Release \
        /p:TreatWarningsAsErrors=false \
        /p:CentralPackageVersionsFile=/src/WorkTrack.Identity.New/Directory.Packages.props && \
    echo "✓ Identity.Contracts built successfully" || \
    (echo "⚠ Identity.Contracts restore/build failed, but continuing..." && true)

# Затем восстанавливаем Template проекты
WORKDIR /src/WorkTrack.Template.New
RUN dotnet restore src/Template.Api/Template.Api.csproj || true

# Собираем все проекты Template по отдельности (игнорируя Identity.Contracts)
WORKDIR /src/WorkTrack.Template.New
RUN dotnet build src/Template.Domain/Template.Domain.csproj -c Release --no-restore /p:TreatWarningsAsErrors=false || true && \
    dotnet build src/Template.Contracts/Template.Contracts.csproj -c Release --no-restore /p:TreatWarningsAsErrors=false || true && \
    dotnet build src/Template.Application/Template.Application.csproj -c Release --no-restore /p:TreatWarningsAsErrors=false || true && \
    dotnet build src/Template.Infrastructure/Template.Infrastructure.csproj -c Release --no-restore /p:TreatWarningsAsErrors=false || true && \
    dotnet build src/Template.Api/Template.Api.csproj -c Release --no-restore /p:TreatWarningsAsErrors=false || true

# Создаем Directory.Build.props в Identity.Contracts для явного указания пути к Directory.Packages.props
# Identity.Contracts находится в /src/WorkTrack.Identity.New/src/Identity.Contracts/
# Directory.Packages.props находится в /src/WorkTrack.Identity.New/
RUN echo "Creating Directory.Build.props in Identity.Contracts..." && \
    mkdir -p /src/WorkTrack.Identity.New/src/Identity.Contracts && \
    printf '<Project>\n  <PropertyGroup>\n    <CentralPackageVersionsFile>$(MSBuildThisFileDirectory)../../Directory.Packages.props</CentralPackageVersionsFile>\n    <ManagePackageVersionsCentrally>true</ManagePackageVersionsCentrally>\n  </PropertyGroup>\n</Project>\n' > /src/WorkTrack.Identity.New/src/Identity.Contracts/Directory.Build.props && \
    echo "✓ Directory.Build.props created in Identity.Contracts" && \
    cat /src/WorkTrack.Identity.New/src/Identity.Contracts/Directory.Build.props && \
    echo "Verifying Directory.Packages.props exists..." && \
    ls -la /src/WorkTrack.Identity.New/Directory.Packages.props && \
    echo "✓ Directory.Packages.props found"

# Восстанавливаем Identity.Contracts отдельно с явным указанием пути
# Identity.Contracts будет собран автоматически как зависимость Template.Application

# Публикуем API проект
WORKDIR /src/WorkTrack.Template.New/src/Template.Api
RUN dotnet publish -c Release -o /app/publish \
    /p:TreatWarningsAsErrors=false \
    /nowarn:IDE0040,CA1304 \
    /p:RestorePackagesWithLockFile=false \
    /p:CentralPackageVersionsFile=/src/WorkTrack.Identity.New/Directory.Packages.props \
    /p:ManagePackageVersionsCentrally=true

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

# Устанавливаем wget для health check
RUN apt-get update && apt-get install -y wget && rm -rf /var/lib/apt/lists/*

# Копируем опубликованные файлы
COPY --from=build /app/publish .

# Health check
HEALTHCHECK --interval=30s --timeout=10s --start-period=40s --retries=3 \
  CMD wget --quiet --tries=1 --spider http://localhost:8080/health || exit 1

EXPOSE 8080
ENTRYPOINT ["dotnet", "Template.Api.dll"]
