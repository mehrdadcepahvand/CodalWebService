using System.Data.Entity;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace CodalWebService.Models
{
	// The class name must exactly match your auto-generated context name: BCR_CustomerEnt
	public partial class BCR_CodalEntities : DbContext
	{
		public override int SaveChanges()
		{
			ApplyPersianCharacters();
			return base.SaveChanges();
		}

		public override Task<int> SaveChangesAsync(CancellationToken cancellationToken)
		{
			ApplyPersianCharacters();
			return base.SaveChangesAsync(cancellationToken);
		}

		private void ApplyPersianCharacters()
		{
			var entries = ChangeTracker.Entries()
				.Where(e => e.State == EntityState.Added || e.State == EntityState.Modified);

			foreach (var entry in entries)
			{
				var stringPropertyNames = entry.CurrentValues.PropertyNames
					.Where(name => entry.CurrentValues[name] is string);

				foreach (var propName in stringPropertyNames)
				{
					var currentValue = entry.CurrentValues[propName] as string;

					if (!string.IsNullOrEmpty(currentValue))
					{
						var newValue = currentValue.Replace("ي", "ی").Replace("ك", "ک");

						if (currentValue != newValue)
						{
							entry.CurrentValues[propName] = newValue;
						}
					}
				}
			}
		}
	}
}
