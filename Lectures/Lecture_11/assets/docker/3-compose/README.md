# 3. An application and its database

```sh
docker compose up --detach --build
curl -X POST http://localhost:8083/Soup
curl http://localhost:8083
```

- The application finds the database by the name `db`, which is the name of the service in `compose.yaml`.
- `docker compose down` deletes the containers, the data stay in the volume. `docker compose down --volumes` deletes the data too.
- The password `soup` is only for your computer. Set another one in the variable `DB_PASSWORD` or in a file `.env`, which does not belong to git.
- To look into the database, run `docker compose --profile tools up --detach` and open <http://localhost:8084>. System PostgreSQL, server `db`, username `app`, database `recipes`.
