import 'package:autorent_desktop/models/city.dart';
import 'package:autorent_desktop/providers/base_provider.dart';

class CityProvider extends BaseProvider<City> {
  CityProvider() : super("Cities");

  @override
  City fromJson(data) {
    return City.fromJson(data);
  }
}
