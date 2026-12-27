// GENERATED CODE - DO NOT MODIFY BY HAND

part of 'vehicle.dart';

// **************************************************************************
// JsonSerializableGenerator
// **************************************************************************

Vehicle _$VehicleFromJson(Map<String, dynamic> json) => Vehicle(
      id: (json['id'] as num?)?.toInt(),
      name: json['name'] as String?,
      description: json['description'] as String?,
      categoryId: (json['categoryId'] as num?)?.toInt(),
      categoryName: json['categoryName'] as String?,
      dailyPrice: (json['dailyPrice'] as num?)?.toDouble(),
      currency: json['currency'] as String?,
      registrationNumber: json['registrationNumber'] as String?,
      fuelTypeId: (json['fuelTypeId'] as num?)?.toInt(),
      fuelTypeName: json['fuelTypeName'] as String?,
      transmissionTypeId: (json['transmissionTypeId'] as num?)?.toInt(),
      transmissionTypeName: json['transmissionTypeName'] as String?,
      seats: (json['seats'] as num?)?.toInt(),
      capacityKg: (json['capacityKg'] as num?)?.toInt(),
      status: json['status'] as String?,
      pickupLocationId: (json['pickupLocationId'] as num?)?.toInt(),
      pickupLocationName: json['pickupLocationName'] as String?,
      cityName: json['cityName'] as String?,
      primaryImageId: (json['primaryImageId'] as num?)?.toInt(),
      images: (json['images'] as List<dynamic>?)
          ?.map((e) => VehicleImage.fromJson(e as Map<String, dynamic>))
          .toList(),
    );

Map<String, dynamic> _$VehicleToJson(Vehicle instance) => <String, dynamic>{
      'id': instance.id,
      'name': instance.name,
      'description': instance.description,
      'categoryId': instance.categoryId,
      'categoryName': instance.categoryName,
      'dailyPrice': instance.dailyPrice,
      'currency': instance.currency,
      'registrationNumber': instance.registrationNumber,
      'fuelTypeId': instance.fuelTypeId,
      'fuelTypeName': instance.fuelTypeName,
      'transmissionTypeId': instance.transmissionTypeId,
      'transmissionTypeName': instance.transmissionTypeName,
      'seats': instance.seats,
      'capacityKg': instance.capacityKg,
      'status': instance.status,
      'pickupLocationId': instance.pickupLocationId,
      'pickupLocationName': instance.pickupLocationName,
      'cityName': instance.cityName,
      'primaryImageId': instance.primaryImageId,
      'images': instance.images,
    };
