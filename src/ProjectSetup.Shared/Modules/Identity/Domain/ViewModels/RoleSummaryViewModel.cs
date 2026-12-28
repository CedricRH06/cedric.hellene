using System;
using System.Collections.Generic;
using System.Text;

namespace ProjectSetup.Shared.Modules.Identity.Domain.ViewModels
{
    public class RoleSummaryViewModel
    {
        public Guid Id { get; set; }

        public string Name { get; set; } = string.Empty;

        public string? Description { get; set; }
    }
}