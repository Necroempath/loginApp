using System.Net;
using System.Text.Json;
using LoginApp.Backend;
using LoginApp.Backend.Configurtors;
using LoginApp.Backend.Data;
using LoginApp.Backend.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

var connectionString = JsonConfigurationBuilder.GetBuilder().GetConnectionString("Default");

var options = new DbContextOptionsBuilder<AppDbContext>().UseSqlServer(connectionString).Options;

using HttpListener listener = new();
listener.Prefixes.Add("http://localhost:8080/");

listener.Start();
Console.WriteLine("Started listening...");

while (listener.IsListening)
{
    await using AppDbContext dbContext = new(options);

    var context = listener.GetContext();
    var response = context.Response;
    var request = context.Request;

    switch (request.HttpMethod)
    {
        case "GET":

            break;
        case "POST":
            var body = await new StreamReader(request.InputStream).ReadToEndAsync();
            var decoded = WebUtility.UrlDecode(body);
            
            if (request.RawUrl == "/login")
            {
                var loginDto = GetLoginDtoFromQuery(decoded);
                
                AuthenticationResult result = Authenticate(loginDto, dbContext);

                if (result is AuthenticationResult.IncorrectPassword or AuthenticationResult.MissingUser)
                {
                    Respond("Incorrect username or password", response);
                    
                    break;
                }

                Respond($"Welcome {loginDto.Name}!", response);
            }
            else if (request.RawUrl == "/register")
            {
                var signupDto = GetSignupDtoFromQuery(decoded);

                switch (Register(signupDto, dbContext))
                {
                    case RegistrationResult.ExistingUsername:
                        Respond($"User by name {signupDto.Name} already exists", response);
                        
                        break;
                    
                    case RegistrationResult.UnmatchingPasswords:
                        Respond($"Passwords do not match", response);

                        break;
                    
                    case RegistrationResult.Registered:
                        User user = new (signupDto.Name, signupDto.Password);
                        dbContext.Add(user);
                        dbContext.SaveChanges();
                        
                        Respond($"User by name {signupDto.Name} registered", response);
                        
                        break;
                }
            }
            
            break;
    }
}

LoginDto GetLoginDtoFromQuery(string queryString)
{
    var pairs = queryString.Split('&');
    var username = pairs[0].Split('=')[1];
    var password = pairs[1].Split('=')[1];

    return new LoginDto(username, password);
}

SignupDto GetSignupDtoFromQuery(string queryString)
{
    var pairs = queryString.Split('&');
    var username = pairs[0].Split('=')[1];
    var password = pairs[1].Split('=')[1];
    var confirmationPassword = pairs[2].Split('=')[1];
    
    return new(username, password, confirmationPassword);
}

AuthenticationResult Authenticate(LoginDto dto, AppDbContext dbContext)
{
    var user = dbContext.Users.FirstOrDefault(u => u.Name == dto.Name);

    if (user == null)
    {
        return AuthenticationResult.MissingUser;
    }

    if (user.Password != dto.Password)
    {
        return AuthenticationResult.IncorrectPassword;
    }

    return AuthenticationResult.Authenticated;
}

RegistrationResult Register(SignupDto dto, AppDbContext dbContext)
{
    if (dto.Password != dto.ConfirmationPassword)
    {
        return RegistrationResult.UnmatchingPasswords;
    }
    if (dbContext.Users.Any(u => u.Name == dto.Name))
    {
        return RegistrationResult.ExistingUsername;
    }
    
    return RegistrationResult.Registered;
}

void Respond(string message, HttpListenerResponse response)
{
    var writer = new StreamWriter(response.OutputStream);
    
    writer.Write(message);
    writer.Close();
}