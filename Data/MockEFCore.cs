using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;

namespace Microsoft.EntityFrameworkCore
{
    public class DbContext : IDisposable
    {
        public DbContext() {}
        public DbContext(object options) {}

        public virtual int SaveChanges() { return 0; }
        public virtual System.Threading.Tasks.Task<int> SaveChangesAsync(System.Threading.CancellationToken cancellationToken = default)
        {
            return System.Threading.Tasks.Task.FromResult(0);
        }
        public DatabaseFacade Database { get; } = new DatabaseFacade();
        public ChangeTracking.ChangeTracker ChangeTracker { get; } = new ChangeTracking.ChangeTracker();
        public void Dispose() {}
        protected virtual void OnConfiguring(DbContextOptionsBuilder optionsBuilder) {}
        protected virtual void OnModelCreating(ModelBuilder modelBuilder) {}
    }

    public class DatabaseFacade { public void Migrate() {} }

    public class DbContextOptions<T> {}
    public class DbContextOptionsBuilder<T>
    {
        public DbContextOptions<T> Options => new DbContextOptions<T>();
    }
    public class DbContextOptionsBuilder
    {
        public bool IsConfigured => true;
    }

    public class ModelBuilder
    {
        public EntityTypeBuilder<T> Entity<T>() where T : class => new EntityTypeBuilder<T>();
        public EntityTypeBuilder<T> Entity<T>(Action<EntityTypeBuilder<T>> buildAction) where T : class
        {
            var builder = new EntityTypeBuilder<T>();
            buildAction(builder);
            return builder;
        }
    }

    public class EntityTypeBuilder<T> where T : class
    {
        public void HasKey(Func<T, object> keyExpression) {}
        public IndexBuilder HasIndex(Func<T, object> indexExpression) => new IndexBuilder();
        public PropertyBuilder Property(Func<T, object> propertyExpression) => new PropertyBuilder();
        public ReferenceNavigationBuilder<T, TRelated> HasOne<TRelated>(Func<T, TRelated> navigationExpression) where TRelated : class
            => new ReferenceNavigationBuilder<T, TRelated>();
    }

    public class IndexBuilder
    {
        public IndexBuilder IsUnique() => this;
        public IndexBuilder HasDatabaseName(string name) => this;
    }

    public class PropertyBuilder
    {
        public PropertyBuilder HasMaxLength(int max) => this;
        public PropertyBuilder IsRequired() => this;
        public PropertyBuilder HasConversion<TEnum>() => this;
    }

    public class ReferenceNavigationBuilder<T, TRelated> where T : class where TRelated : class
    {
        public ReferenceCollectionBuilder<TRelated, T> WithMany(Func<TRelated, IEnumerable<T>>? navigationExpression = null)
            => new ReferenceCollectionBuilder<TRelated, T>();
    }

    public class ReferenceCollectionBuilder<TPrincipal, TDependent> where TPrincipal : class where TDependent : class
    {
        public ReferenceCollectionBuilder<TPrincipal, TDependent> HasForeignKey(Func<TDependent, object> foreignKeyExpression) => this;
        public void OnDelete(DeleteBehavior deleteBehavior) {}
    }

    public enum DeleteBehavior { Restrict, SetNull, Cascade }

    /// <summary>
    /// No-op extension methods that replace EF Core's Include / AsNoTracking.
    /// These operate on IEnumerable&lt;T&gt; so they work with plain List&lt;T&gt;.
    /// </summary>
    public static class EntityFrameworkQueryableExtensions
    {
        public static IEnumerable<T> Include<T, TProperty>(this IEnumerable<T> source, Expression<Func<T, TProperty>> navigationPropertyPath) where T : class
            => source;
        public static IEnumerable<T> AsNoTracking<T>(this IEnumerable<T> source) where T : class
            => source;
    }

    /// <summary>
    /// In-memory collection that mimics an EF Core DbSet.
    /// Inherits from List&lt;T&gt; so it supports Add/Remove/indexer
    /// and all standard LINQ-to-Objects operators.
    /// </summary>
    public class DbSet<T> : List<T> where T : class
    {
        public void Update(T entity) { /* no-op for in-memory */ }

        public void RemoveRange(IEnumerable<T> entities)
        {
            foreach (var e in entities.ToList()) this.Remove(e);
        }

        public void AddRange(params T[] entities)
        {
            foreach (var e in entities) this.Add(e);
        }

        public T? Find(params object[] keyValues)
        {
            if (keyValues == null || keyValues.Length == 0) return null;
            foreach (T item in this)
            {
                var prop = item.GetType().GetProperty("Id");
                if (prop != null && object.Equals(prop.GetValue(item), keyValues[0]))
                    return item;
            }
            return null;
        }
    }

    public static class NpgsqlDbContextOptionsBuilderExtensions
    {
        public static DbContextOptionsBuilder<TContext> UseNpgsql<TContext>(this DbContextOptionsBuilder<TContext> builder, string connectionString)
            where TContext : DbContext => builder;
        public static DbContextOptionsBuilder UseNpgsql(this DbContextOptionsBuilder builder, string connectionString)
            => builder;
    }
}

namespace Microsoft.EntityFrameworkCore.ChangeTracking
{
    public class ChangeTracker
    {
        public IEnumerable<EntityEntry<T>> Entries<T>() where T : class
            => Enumerable.Empty<EntityEntry<T>>();
        public bool HasChanges() => false;
    }

    public class EntityEntry<T> where T : class
    {
        public T Entity { get; set; } = null!;
        public EntityState State { get; set; }
        public PropertyEntry<T, TProperty> Property<TProperty>(Func<T, TProperty> propertyExpression)
            => new PropertyEntry<T, TProperty>();
    }

    public class PropertyEntry<T, TProperty> where T : class
    {
        public bool IsModified { get; set; }
        public object? OriginalValue { get; set; }
        public TProperty CurrentValue { get; set; } = default!;
    }

    public enum EntityState { Modified, Added, Deleted, Unchanged, Detached }
}
