# Photos

## dev docker build
docker compose -f docker-compose.dev.yml build --no-cache

## dev docker up
docker compose -f docker-compose.dev.yml up -d --build --force-recreate 

poznamka: nutno vyplnit appsettings na be vhodnými daty a vytvořit usera v db!
