// GENERATED CODE - DO NOT MODIFY BY HAND

part of 'transmission_type.dart';

// **************************************************************************
// JsonSerializableGenerator
// **************************************************************************

TransmissionType _$TransmissionTypeFromJson(Map<String, dynamic> json) =>
    TransmissionType(
      id: (json['id'] as num?)?.toInt(),
      name: json['name'] as String?,
      isActive: json['isActive'] as bool?,
    );

Map<String, dynamic> _$TransmissionTypeToJson(TransmissionType instance) =>
    <String, dynamic>{
      'id': instance.id,
      'name': instance.name,
      'isActive': instance.isActive,
    };
