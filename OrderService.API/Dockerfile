FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 8080

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["OrderService.API/OrderService.API.csproj", "OrderService.API/"]
COPY ["OrderService.BLL/OrderService.BLL.csproj", "OrderService.BLL/"]
COPY ["OrderService.DAL/OrderService.DAL.csproj", "OrderService.DAL/"]
COPY ["OrderService.Common/OrderService.Common.csproj", "OrderService.Common/"]

RUN dotnet restore "OrderService.API/OrderService.API.csproj"

COPY . .
RUN dotnet build "OrderService.API/OrderService.API.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "OrderService.API/OrderService.API.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "OrderService.API.dll"]
