import 'package:json_annotation/json_annotation.dart';

part 'vehicle_category.g.dart';

@JsonSerializable()
class VehicleCategory {
  final int? id;
  final String? name;
  final String? description;
  final bool? isActive;

  VehicleCategory({
    this.id,
    this.name,
    this.description,
    this.isActive,
  });

  factory VehicleCategory.fromJson(Map<String, dynamic> json) =>
      _$VehicleCategoryFromJson(json);

  Map<String, dynamic> toJson() => _$VehicleCategoryToJson(this);
}
