# 1. A page in a container

The smallest image: a web server and one page.

```sh
docker build -t page .
docker run --rm -p 8081:80 page
```

Open <http://localhost:8081>.
