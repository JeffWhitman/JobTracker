namespace JobTracker.Security;

/// <summary>
/// The three Entra ID App Roles for this app. The VALUES here must match
/// the "Value" field of the app roles created in the Azure portal
/// (App registrations -> Job Tracker -> App roles). Entra puts the
/// assigned roles in the sign-in token as "roles" claims, and
/// [Authorize(Roles = ...)] / User.IsInRole(...) check them.
///
///   Admin  - everything, including delete
///   Editor - add and edit applications and interviews, but no delete
///   Viewer - read-only
/// </summary>
public static class AppRoles
{
    public const string Admin = "Admin";
    public const string Editor = "Editor";
    public const string Viewer = "Viewer";

    /// <summary>Anyone with a role may view. Viewing requires sign-in.</summary>
    public const string All = Admin + "," + Editor + "," + Viewer;

    /// <summary>Who may add or edit records.</summary>
    public const string Editors = Admin + "," + Editor;
}
