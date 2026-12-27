import 'package:autorent_desktop/models/country.dart';
import 'package:autorent_desktop/providers/base_provider.dart';

class CountryProvider extends BaseProvider<Country> {
  CountryProvider() : super("Countries");

  @override
  Country fromJson(data) {
    return Country.fromJson(data);
  }
}
