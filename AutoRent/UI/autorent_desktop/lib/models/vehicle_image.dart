import 'package:json_annotation/json_annotation.dart';

part 'vehicle_image.g.dart';

@JsonSerializable()
class VehicleImage {
  final int? id;
  final int? vehicleId;
  final String? fileName;
  final String? contentType;
  final bool? isPrimary;
  final String? base64Content;

  VehicleImage({
    this.id,
    this.vehicleId,
    this.fileName,
    this.contentType,
    this.isPrimary,
    this.base64Content,
  });

  factory VehicleImage.fromJson(Map<String, dynamic> json) =>
      _$VehicleImageFromJson(json);

  Map<String, dynamic> toJson() => _$VehicleImageToJson(this);
}
