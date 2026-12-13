var builder = DistributedApplication.CreateBuilder(args);

builder.AddDotnetProject("minecraft-server", "../Minecraft Server/Minecraft Server.csproj");

builder.Build().Run();
