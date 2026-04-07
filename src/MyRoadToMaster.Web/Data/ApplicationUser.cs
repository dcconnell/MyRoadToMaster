// Re-export ApplicationUser from Core so scaffolded Identity components keep working.
// All `@using MyRoadToMaster.Web.Data` directives in Account pages will pick up this type.
global using MyRoadToMaster.Core.Models.Entities;

namespace MyRoadToMaster.Web.Data;

