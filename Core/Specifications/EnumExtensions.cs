
using System.ComponentModel.DataAnnotations;
using System.Reflection;

namespace Core.Specifications
{
    /// <summary>
    /// Extension methodهای مربوط به Enum.
    /// </summary>
    public static class EnumExtensions
    {
        /// <summary>
        /// عنوان نمایشی enum را از [Display(Name = "...")] برمی‌گرداند.
        /// در صورت نبود Display، نام عضو enum برگردانده می‌شود.
        /// </summary>
        public static string GetDisplayName(this Enum value)
        {
            var member = value.GetType().GetMember(value.ToString()).FirstOrDefault();
            var display = member?.GetCustomAttribute<DisplayAttribute>();
            return display?.Name ?? value.ToString();
        }

        public static string GetFlagsDisplayName(this Enum value)
        {
            var type = value.GetType();
            if (!type.IsDefined(typeof(FlagsAttribute), false))
                return value.GetDisplayName();

            var names = Enum.GetValues(type)
                .Cast<Enum>()
                .Where(v => Convert.ToInt64(v) != 0 && value.HasFlag(v))
                .Select(v => v.GetDisplayName());

            return string.Join("، ", names);
        }
    }


}