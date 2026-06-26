FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY . .
RUN dotnet restore Maza.slnx
RUN dotnet publish src/Admin/Maza.Admin.csproj -c Release -o /app/publish

FROM nginx:1.29-alpine
COPY --from=build /app/publish/wwwroot /usr/share/nginx/html
COPY infrastructure/nginx/admin.conf /etc/nginx/conf.d/default.conf
EXPOSE 80

