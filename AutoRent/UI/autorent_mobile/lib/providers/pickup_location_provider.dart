import 'package:autorent_mobile/models/pickup_location.dart';
import 'package:autorent_mobile/providers/base_provider.dart';

class PickupLocationProvider extends BaseProvider<PickupLocation> {
  PickupLocationProvider() : super('PickupLocations');

  @override
  PickupLocation fromJson(data) {
    return PickupLocation.fromJson(data);
  }
}
