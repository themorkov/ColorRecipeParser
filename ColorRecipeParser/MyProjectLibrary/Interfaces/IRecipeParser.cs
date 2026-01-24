using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using ColorRecipeParser.MyProjectLibrary.Model;

namespace ColorRecipeParser.MyProjectLibrary.Interfaces
{
    public interface IRecipeParser
    {
        string ResourceName { get; }
        Task<List<RawMix>> ParseAsync(Stream pdfStream);
    }
}
