FROM ubuntu:22.04

WORKDIR /app
COPY bin/Release/net10.0/linux-x64/publish/TCPTest .

RUN chmod +x TCPTest

ENTRYPOINT ["./TCPTest"]
