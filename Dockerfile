# Stage 1: Build the application
FROM mcr.microsoft.com/dotnet/sdk:6.0 AS build
WORKDIR /app

# Copy csproj and restore dependencies
COPY *.csproj ./
RUN dotnet restore

# Copy remaining source code
COPY . ./

# Publish the project
RUN dotnet publish -c Release -o out

# Stage 2: Runtime image
FROM mcr.microsoft.com/dotnet/aspnet:6.0
WORKDIR /app

# Copy published output from build stage
COPY --from=build /app/out .

# Configure Kestrel to listen on port 5000
ENV ASPNETCORE_URLS=http://+:5000

# Expose port
EXPOSE 5000

# Start the application
ENTRYPOINT ["dotnet", "ChatSignalR.dll"]
