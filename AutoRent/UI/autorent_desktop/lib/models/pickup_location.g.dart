// GENERATED CODE - DO NOT MODIFY BY HAND

part of 'pickup_location.dart';

// **************************************************************************
// JsonSerializableGenerator
// **************************************************************************

PickupLocation _$PickupLocationFromJson(Map<String, dynamic> json) =>
    PickupLocation(
      id: (json['id'] as num?)?.toInt(),
      name: json['name'] as String?,
      address: json['address'] as String?,
      cityId: (json['cityId'] as num?)?.toInt(),
      cityName: json['cityName'] as String?,
      countryId: (json['countryId'] as num?)?.toInt(),
      countryName: json['countryName'] as String?,
      isActive: json['isActive'] as bool?,
    );

Map<String, dynamic> _$PickupLocationToJson(PickupLocation instance) =>
    <String, dynamic>{
      'id': instance.id,
      'name': instance.name,
      'address': instance.address,
      'cityId': instance.cityId,
      'cityName': instance.cityName,
      'countryId': instance.countryId,
      'countryName': instance.countryName,
      'isActive': instance.isActive,
    };
