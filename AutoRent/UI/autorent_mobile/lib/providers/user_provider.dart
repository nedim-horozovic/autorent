import 'dart:convert';

import 'package:autorent_mobile/providers/base_provider.dart';
import 'package:http/http.dart' as http;

import '../models/user.dart';

class UserProvider extends BaseProvider<User> {
  UserProvider() : super("Users");

  @override
  User fromJson(data) {
    return User.fromJson(data);
  }

  Future<User> getProfile() async {
    var url = "${BaseProvider.baseUrl}$endpoint/me";
    var uri = Uri.parse(url);
    var headers = createHeaders();

    http.Response response = await http.get(uri, headers: headers);
    validateResponse(response);
    var data = jsonDecode(response.body);
    return fromJson(data);
  }

  Future<User> updateProfile(dynamic request) async {
    var url = "${BaseProvider.baseUrl}$endpoint/me";
    var uri = Uri.parse(url);
    var headers = createHeaders();

    var jsonRequest = jsonEncode(request);
    http.Response response = await http.put(uri, headers: headers, body: jsonRequest);
    validateResponse(response);
    var data = jsonDecode(response.body);
    return fromJson(data);
  }

  Future<dynamic> changePassword(dynamic object) async {
    var url = "${BaseProvider.baseUrl}$endpoint/ChangePassword";

    var uri = Uri.parse(url);

    var jsonRequest = jsonEncode(object);
    var headers = createHeaders();

    http.Response response = await http.put(uri, headers: headers, body: jsonRequest);

    validateResponse(response);
  }
}
