FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /src
COPY ["YaGU_TodoApi.csproj", "."]
RUN dotnet restore "./YaGU_TodoApi.csproj"
COPY . .
WORKDIR "/src/."
RUN dotnet build "YaGU_TodoApi.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "YaGU_TodoApi.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "YaGU_TodoApi.dll"]
