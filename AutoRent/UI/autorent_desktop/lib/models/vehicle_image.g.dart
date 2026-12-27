// GENERATED CODE - DO NOT MODIFY BY HAND

part of 'vehicle_image.dart';

// **************************************************************************
// JsonSerializableGenerator
// **************************************************************************

VehicleImage _$VehicleImageFromJson(Map<String, dynamic> json) => VehicleImage(
      id: (json['id'] as num?)?.toInt(),
      vehicleId: (json['vehicleId'] as num?)?.toInt(),
      fileName: json['fileName'] as String?,
      contentType: json['contentType'] as String?,
      isPrimary: json['isPrimary'] as bool?,
      base64Content: json['base64Content'] as String?,
    );

Map<String, dynamic> _$VehicleImageToJson(VehicleImage instance) =>
    <String, dynamic>{
      'id': instance.id,
      'vehicleId': instance.vehicleId,
      'fileName': instance.fileName,
      'contentType': instance.contentType,
      'isPrimary': instance.isPrimary,
      'base64Content': instance.base64Content,
    };
