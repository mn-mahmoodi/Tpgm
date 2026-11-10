using AutoMapper;
using Core.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace Application.Mappings
{
    /// <summary>
    /// نمونه: cfg.CreateMap&lt;AssetEntity, AssetDto&gt;()
    ///   .ForMember(d => d.StatusName,  o => o.MapFrom(s => s.Status.ToString()))
    ///   .ForMember(d => d.StatusTitle, o => o.MapFrom&lt;EnumTitleResolver&lt;AssetEntity, AssetDto, AssetStatus&gt;, AssetStatus&gt;(s => s.Status));
    /// </summary>
    public sealed class EnumTitleResolver<TSource, TDestination, TEnum>
        : IMemberValueResolver<TSource, TDestination, TEnum, string?> where TEnum : struct, Enum
    {
        private readonly IEnumLabelProvider _labels;
        public EnumTitleResolver(IEnumLabelProvider labels) => _labels = labels;
        public string? Resolve(TSource source, TDestination destination, TEnum member, string? destMember, ResolutionContext context)
            => _labels.GetTitle(member);
    }

    public sealed class NullableEnumTitleResolver<TSource, TDestination, TEnum>
        : IMemberValueResolver<TSource, TDestination, TEnum?, string?> where TEnum : struct, Enum
    {
        private readonly IEnumLabelProvider _labels;
        public NullableEnumTitleResolver(IEnumLabelProvider labels) => _labels = labels;
        public string? Resolve(TSource source, TDestination destination, TEnum? member, string? destMember, ResolutionContext context)
            => member.HasValue ? _labels.GetTitle(member.Value) : null;
    }
}
