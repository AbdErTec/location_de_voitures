FROM mysql:8

#env variables
ENV MYSQL_DATABASE=locVoituresDB
ENV MYSQL_ALLOW_EMPTY_PASSWORD=yes

COPY ./init.sql /docker-entrypoint-initdb.d/init.sql
