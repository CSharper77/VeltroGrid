using Microsoft.Extensions.DependencyInjection;
using Reflectify.Extensions;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace VeltroGrid.Extensions;

public static class Installer 
{
    public static void AddVitroGrid(this IServiceCollection services)
    {
        services.AddReflectify(e =>
        {

        });
    }
}
