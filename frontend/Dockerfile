
# 1. React uygulamasını hazırla
FROM node:22-alpine AS build
WORKDIR /app

# Gerekli paketleri kur
COPY package*.json ./
RUN npm ci

# React dosyalarını kopyala ve derle
COPY . .
RUN npm run build

# 2. Hazırlanan web sitesini sun
FROM nginx:alpine
COPY --from=build /app/dist /usr/share/nginx/html
COPY nginx.conf /etc/nginx/templates/default.conf.template
ENV API_ORIGIN=http://api:8080

# Web sunucusunun portu
EXPOSE 80

CMD ["nginx", "-g", "daemon off;"]
