using Microsoft.AspNetCore.DataProtection.KeyManagement;

namespace Kletsinan.Abstract
{
    public abstract class MyEntity<TKey>
    {
        public abstract TKey GetId();

        public DateTime? UpdatedAt { get; set; }

        public bool IsDeleted { get; set; }

        public void Touch()
        {
            UpdatedAt = DateTime.UtcNow;
        }

        public void SoftDelete()
        {
            IsDeleted = true;
        }

        public override string ToString()
        {
            return $"{GetType().Name} [{GetId()}]";
        }
    }
}
