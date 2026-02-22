# ASP.NET Core Web Server (operation donoteven to the world !)

This little project is a ASP.NET Core web server written in C# with the help of Copilot. I made this to try and host my future updated portfolio and other projects I have in mind. the bin and obj folders contain .net sdk files created by the copilot after installing .net sdk from microsoft online. launchsettings in the properties folder is used to set app URLs and environment variables, whilst program.cs controls the application to add routes and controllers. after running dotnet run in the terminal the server will run on the provided localhost, in my case :5007.

# Features
- Responds to HTTP GET requests at `/` with "donoteven shall rule the world soon"

# Running the Server
1. .NET SDK is a requirement (version 9.0 or later).
2. Run `dotnet run` in the project directory.
3. Open browser and go to http://localhost:5007 to see the response.

# Project Structure
- Program.cs: Entry point and HTTP endpoint definition.
