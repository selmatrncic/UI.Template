namespace UI.Template.Framework.Configurations;

/// <summary>
/// The configuration for the tests.
/// </summary>
public static class WebConfiguration
{
   public static string BaseUrl { get; private set; } = "https://eshop-demo-766125429055.europe-central2.run.app/";
    public static string UserName { get; private set; } = "trncic";  
    public static string UserPassword { get; private set; } = "stela";

    

    static WebConfiguration()
    {
        
    }

    /// <summary>
    /// Base URL of the application under test. For example: https://www.test.cz
    /// </summary>
    //public static string BaseUrl { get; private set; }

    /// <summary>
    /// User name for authentication.
    /// </summary>
    //public static string UserName { get; private set; }

    /// <summary>
    /// User password for authentication.
    /// </summary>
    //public static string UserName { get; private set; }
}



