FROM mcr.microsoft.com/mssql/server:2022-latest

USER root

# Install sqlcmd tools
RUN apt-get update \
 && apt-get install -y curl gnupg apt-transport-https \
 && curl https://packages.microsoft.com/keys/microsoft.asc | apt-key add - \
 && curl https://packages.microsoft.com/config/ubuntu/22.04/prod.list > /etc/apt/sources.list.d/mssql-release.list \
 && apt-get update \
 && ACCEPT_EULA=Y apt-get install -y mssql-tools18 unixodbc-dev \
 && echo 'export PATH="$PATH:/opt/mssql-tools18/bin"' >> ~/.bashrc

ENV ACCEPT_EULA=Y
ENV MSSQL_PID=Express
ENV SA_PASSWORD=Test@123

COPY db/init.sql /usr/src/app/init.sql
COPY entrypoint.sh /entrypoint.sh

USER root
RUN chmod +x /entrypoint.sh
USER mssql

ENTRYPOINT ["/entrypoint.sh"]
