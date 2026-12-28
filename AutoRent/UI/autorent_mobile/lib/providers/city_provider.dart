import 'package:autorent_mobile/models/city.dart';
import 'package:autorent_mobile/providers/base_provider.dart';

class CityProvider extends BaseProvider<City> {
  CityProvider() : super('Cities');

  @override
  City fromJson(data) {
    return City.fromJson(data);
  }
}
