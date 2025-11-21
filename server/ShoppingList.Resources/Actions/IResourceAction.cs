using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ShoppingList.Resources.Actions
{
    public interface IResourceAction<in TResourceParameters, TResourceResult>
    {
        Task<TResourceResult> Execute(TResourceParameters parameters);
    }
}
