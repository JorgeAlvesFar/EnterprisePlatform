# EnterprisePlatform frontend — independent static image (React/TS → nginx).
# Build from repo (frontend context):
#   docker build -t enterpriseplatform-frontend ./frontend
#
# Separate from the API image; no connection strings or API secrets belong here.

FROM node:22-alpine AS build
WORKDIR /app

COPY package.json package-lock.json ./
RUN npm ci

COPY . .
RUN npm run build

FROM nginxinc/nginx-unprivileged:1.27-alpine AS final
COPY --from=build /app/dist /usr/share/nginx/html

# Unprivileged nginx listens on 8080
EXPOSE 8080
