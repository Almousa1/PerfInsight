namespace PerfInsight.Resources.Resources;

public class ViewModelsResource
{
    private static global::System.Resources.ResourceManager _resourceManager;

    public static global::System.Resources.ResourceManager ResourceManager
    {
        get
        {
            if (_resourceManager == null)
            {
                _resourceManager = new global::System.Resources.ResourceManager("PerfInsight.Resources.Resources.ViewModelsResource", typeof(ViewModelsResource).Assembly);
            }
            return _resourceManager;
        }
    }

    public static string Email_Required => ResourceManager.GetString("Email_Required") ?? "Email is required";
    public static string Email_Invalid => ResourceManager.GetString("Email_Invalid") ?? "Invalid email format";
    public static string Password_Required => ResourceManager.GetString("Password_Required") ?? "Password is required";
    public static string Required => ResourceManager.GetString("Required") ?? "This field is required";
    public static string Name_Required => ResourceManager.GetString("Name_Required") ?? "Name is required";
    public static string Phone_Invalid => ResourceManager.GetString("Phone_Invalid") ?? "Invalid phone number";
}
