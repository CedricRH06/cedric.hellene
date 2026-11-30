FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 5032

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ProjectSetup.AppApi/ProjectSetup.AppApi.csproj ProjectSetup.AppApi/
COPY ProjectSetup.ServiceDefaults/ProjectSetup.ServiceDefaults.csproj ProjectSetup.ServiceDefaults/
COPY ProjectSetup.Shared/ProjectSetup.Shared.csproj ProjectSetup.Shared/
RUN dotnet restore ProjectSetup.AppApi/ProjectSetup.AppApi.csproj
COPY . .
WORKDIR /src/ProjectSetup.AppApi
RUN dotnet publish -c $BUILD_CONFIGURATION --self-contained false -o /app/publish

FROM base AS final
COPY --from=build /app/publish ./
USER app
ENTRYPOINT ["dotnet", "ProjectSetup.AppApi.dll"]
