# Basic Blazor Blog Builder

## Description
BBBB is a simple blogging engine perfectly suited for a personal developer blog or portfolio site.  It's built on Blazor .NET 9 using MudBlazor for nicely styled components and the InteractiveAuto render mode for lightning fast page responses and good SEO.

Blog posts are written in Markdown and persisted to a SQL database.  Authentication for the Admin user account is handled by Auth0 with Authorization handled by ASP.NET Identity.  The code is free and open-source, and you are welcome to use it however you like.

## Installation Prerequisites

You will need the .NET 9 SDK installed on your machine, Docker Engine, and the Entity Framework CLI tools package
- Download SDK here: [.NET 9.0 SDK](https://dotnet.microsoft.com/en-us/download/dotnet/9.0)
- [Docker](https://www.docker.com/get-started/)
- From Powershell or your favorite terminal `dotnet tool install --global dotnet-ef` 


## Running the app locally
1. Clone the repo into a local directory of your choice
1. Navigate to the BlogEngine project folder (/BlogEngine/BlogEngine) and start the local dev database with `docker compose up -d` 
1. Start the application by either opening and running it in the IDE of your choice or `dotnet run` from the command line
    - Initial Database migration will run on first startup
    - Database Seeder will populate db with placeholder blog data
4. You now have access to the blog as an unauthorized / anonymous user and can view the home page, filter posts by tag/category, and toggle darkmode on or off


## Adding the Admin account
1. Sign up for a free account at Auth0.com
    1. Create a new application
    1. From the Basic Information tab in Settings, record the Domain and ClientId
    1. In your local BlogEngine project add a JSON object to your configuration, either in User Secrets (preferred, if using Visual Studio) or by creating an appsettings.json file.  These credentials are secret and should never be shared in a public repository
    ``` 
    "Auth0": {
        "Authority": "<your auth0 domain>",
        "ClientId": "<your client Id>"
      }
    ```
    iv. Add the following to the "Allowed Callback URLs" section in Auth0 (ports should match launchSettings.json)
        - `https://localhost:7194/callback, http://localhost:5243/callback`


    v. Add the following to the "Allowed Logout URLS" in Auth0 (ports shoujld match launchSettings.json)
        - `https://localhost:7194/, http://localhost:5243/, https://localhost:7194, http://localhost:5243`


2. In the BlogEngine project's Program.cs file, uncomment the minimal api endpoint at the bottom.
1. Run the application
1. Navigate to `https://localhost:7194/account/login` 
    - You should be redirected to Auth0 to create a new user account and select a password
    - After your account is created and authenticated you should be redirected back to the home page
1. Navigate to `https://localhost:7194/setup/make-me-admin`
    - You should see a confirmation message that your user account has been added to the Admin role
1. Stop the application
1. Re-comment the minimal api at the bottom of the Program.cs file

You should be installed, configured, and ready to start working on your blog!

 
