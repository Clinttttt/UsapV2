namespace Usap.Domain.Users;

public static class AvatarCatalog
{
    public static readonly IReadOnlyList<Avatar> All =
    [
        Avatar.Create(1, "Mystery Fox", "🦊", "#f97316", "#ec4899"),
        Avatar.Create(2, "Silent Star", "⭐", "#8b5cf6", "#6366f1"),
        Avatar.Create(3, "Brave Cat", "🐱", "#ec4899", "#f43f5e"),
        Avatar.Create(4, "Shadow Wolf", "🐺", "#06b6d4", "#3b82f6"),
        Avatar.Create(5, "Gentle Panda", "🐼", "#10b981", "#14b8a6"),
        Avatar.Create(6, "Wild Hawk", "🦅", "#f59e0b", "#f97316"),
        Avatar.Create(7, "Chill Bear", "🐻", "#a855f7", "#ec4899"),
        Avatar.Create(8, "Quick Bunny", "🐰", "#f43f5e", "#f97316"),
        Avatar.Create(9, "Frost Penguin", "🐧", "#38bdf8", "#06b6d4"),
        Avatar.Create(10, "Ember Dragon", "🐉", "#ef4444", "#f97316")
    ];

    public static int PickRandomId() => All[Random.Shared.Next(All.Count)].Id;
}
