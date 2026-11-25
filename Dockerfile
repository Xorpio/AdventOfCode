FROM node:20-alpine AS node-build
WORKDIR /web
COPY src/AdventOfCode.Web/package*.json ./
RUN npm ci
COPY src/AdventOfCode.Web/ ./
RUN npx tailwindcss -i ./wwwroot/css/input.css -o ./wwwroot/css/app.css --minify

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS dotnet-build
WORKDIR /src
COPY . .
COPY --from=node-build /web/wwwroot/css/app.css /src/src/AdventOfCode.Web/wwwroot/css/app.css
RUN dotnet publish src/AdventOfCode.Web -c Release -o /publish

FROM nginx:alpine
COPY nginx.conf /etc/nginx/conf.d/default.conf
COPY --from=dotnet-build /publish/wwwroot /usr/share/nginx/html
EXPOSE 80
