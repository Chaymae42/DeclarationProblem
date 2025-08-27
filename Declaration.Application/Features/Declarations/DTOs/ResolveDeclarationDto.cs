using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Declaration.Application.Features.Declarations.DTOs
{
    public class ResolveDeclarationDto
    {
        public int DeclarationId { get; set; }
        public string ResolvedBy { get; set; } = string.Empty;
        public string Resolution { get; set; } = string.Empty;
    }
}
