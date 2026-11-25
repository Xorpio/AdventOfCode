FROM mcr.microsoft.com/devcontainers/dotnet:1-10.0

# Install .NET 11 SDK on top of the .NET 10 base image
RUN curl -fsSL https://dot.net/v1/dotnet-install.sh \
    | bash /dev/stdin --channel 11.0 --install-dir /usr/share/dotnet
