using System.Collections.Generic;

namespace AlphaEssence.Domain.Entities
{
    public class PermissionSetting
    {
        public int Id { get; set; }
        public string Key { get; set; } = string.Empty;
        public List<string> CanViewRoles { get; set; } = new();
        public List<string> CanEditRoles { get; set; } = new();
    }
}
