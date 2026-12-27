import 'package:autorent_desktop/models/fuel_type.dart';
import 'package:autorent_desktop/providers/base_provider.dart';

class FuelTypeProvider extends BaseProvider<FuelType> {
  FuelTypeProvider() : super("FuelTypes");

  @override
  FuelType fromJson(data) {
    return FuelType.fromJson(data);
  }
}
