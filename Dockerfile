FROM node:20 AS ui
WORKDIR /ui
COPY finance-tracker-ui/package*.json ./
RUN npm ci
COPY finance-tracker-ui/ ./
RUN npm run build

FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
WORKDIR /src
COPY FinanceTracker.Api/ ./FinanceTracker.Api/
COPY --from=ui /ui/dist ./FinanceTracker.Api/wwwroot
RUN dotnet publish FinanceTracker.Api -c Release -o /app

FROM mcr.microsoft.com/dotnet/aspnet:11.0
WORKDIR /app
COPY --from=build /app .
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080
ENTRYPOINT ["dotnet", "FinanceTracker.Api.dll"]
