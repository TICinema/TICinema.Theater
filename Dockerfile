FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Копируем проекты Users
COPY ["TICinema.Theater/TICinema.Theater.Grpc/TICinema.Theater.Grpc.csproj", "TICinema.Theater/TICinema.Theater.Grpc/"]
COPY ["TICinema.Theater/TICinema.Theater.Application/TICinema.Theater.Application.csproj", "TICinema.Theater/TICinema.Theater.Application/"]
COPY ["TICinema.Theater/TICinema.Theater.Domain/TICinema.Theater.Domain.csproj", "TICinema.Theater/TICinema.Theater.Domain/"]
COPY ["TICinema.Theater/TICinema.Theater.Infrastructure/TICinema.Theater.Infrastructure.csproj", "TICinema.Theater/TICinema.Theater.Infrastructure/"]
# Копируем контракты
COPY ["TICinema.Contracts/TICinema.Contracts/TICinema.Contracts.csproj", "TICinema.Contracts/TICinema.Contracts/"]

RUN dotnet restore "TICinema.Users/TICinema.Theater.Grpc/TICinema.Theater.Grpc.csproj"

COPY . .
WORKDIR "/src/TICinema.Theater/TICinema.Theater.Grpc"
RUN dotnet build "TICinema.Theater.Grpc.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "TICinema.Theater.Grpc.csproj" -c Release -o /app/publish

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=publish /app/publish .
EXPOSE 5053
ENTRYPOINT ["dotnet", "TICinema.Theater.Grpc.dll"]