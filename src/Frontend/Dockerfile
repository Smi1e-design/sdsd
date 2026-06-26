FROM node:24-alpine AS build
WORKDIR /app
COPY src/Frontend/package.json ./
RUN npm install
COPY src/Frontend ./
RUN npm run build

FROM nginx:1.29-alpine
COPY --from=build /app/dist /usr/share/nginx/html
COPY infrastructure/nginx/frontend.conf /etc/nginx/conf.d/default.conf
EXPOSE 80

