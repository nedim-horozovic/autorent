import 'package:autorent_mobile/models/vehicle_category.dart';
import 'package:autorent_mobile/providers/base_provider.dart';

class VehicleCategoryProvider extends BaseProvider<VehicleCategory> {
  VehicleCategoryProvider() : super('VehicleCategories');

  @override
  VehicleCategory fromJson(data) {
    return VehicleCategory.fromJson(data);
  }
}
