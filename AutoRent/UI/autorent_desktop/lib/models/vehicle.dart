import 'package:autorent_desktop/models/vehicle_image.dart';
import 'package:json_annotation/json_annotation.dart';

part 'vehicle.g.dart';

@JsonSerializable()
class Vehicle {
  final int? id;
  final String? name;
  final String? description;
  final int? categoryId;
  final String? categoryName;
  final double? dailyPrice;
  final String? currency;
  final String? registrationNumber;
  final int? fuelTypeId;
  final String? fuelTypeName;
  final int? transmissionTypeId;
  final String? transmissionTypeName;
  final int? seats;
  final int? capacityKg;
  final String? status;
  final int? pickupLocationId;
  final String? pickupLocationName;
  final String? cityName;
  final int? primaryImageId;
  final List<VehicleImage>? images;

  Vehicle({
    this.id,
    this.name,
    this.description,
    this.categoryId,
    this.categoryName,
    this.dailyPrice,
    this.currency,
    this.registrationNumber,
    this.fuelTypeId,
    this.fuelTypeName,
    this.transmissionTypeId,
    this.transmissionTypeName,
    this.seats,
    this.capacityKg,
    this.status,
    this.pickupLocationId,
    this.pickupLocationName,
    this.cityName,
    this.primaryImageId,
    this.images,
  });

  factory Vehicle.fromJson(Map<String, dynamic> json) => _$VehicleFromJson(json);

  Map<String, dynamic> toJson() => _$VehicleToJson(this);
}
