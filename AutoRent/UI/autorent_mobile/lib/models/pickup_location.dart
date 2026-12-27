import 'package:json_annotation/json_annotation.dart';

part 'pickup_location.g.dart';

@JsonSerializable()
class PickupLocation {
  final int? id;
  final String? name;
  final String? address;
  final int? cityId;
  final String? cityName;
  final int? countryId;
  final String? countryName;
  final bool? isActive;

  PickupLocation({
    this.id,
    this.name,
    this.address,
    this.cityId,
    this.cityName,
    this.countryId,
    this.countryName,
    this.isActive,
  });

  factory PickupLocation.fromJson(Map<String, dynamic> json) =>
      _$PickupLocationFromJson(json);

  Map<String, dynamic> toJson() => _$PickupLocationToJson(this);
}
