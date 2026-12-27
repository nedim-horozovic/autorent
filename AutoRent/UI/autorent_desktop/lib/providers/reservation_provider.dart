import 'dart:convert';

import 'package:autorent_desktop/models/reservation.dart';
import 'package:autorent_desktop/providers/base_provider.dart';
import 'package:autorent_desktop/utils/api_config.dart';
import 'package:http/http.dart' as http;

class ReservationProvider extends BaseProvider<Reservation> {
  ReservationProvider() : super('Reservations');

  @override
  Reservation fromJson(data) {
    return Reservation.fromJson(data as Map<String, dynamic>);
  }

  Future<Reservation> confirm(int id) {
    return _postAction(id, 'confirm');
  }

  Future<Reservation> reject(int id, String reason) {
    return _postAction(id, 'reject', body: {'reason': reason});
  }

  Future<Reservation> cancel(int id, {String? reason}) {
    return _postAction(id, 'cancel', body: {'reason': reason});
  }

  Future<Reservation> pickUp(int id) {
    return _postAction(id, 'pickup');
  }

  Future<Reservation> complete(int id) {
    return _postAction(id, 'complete');
  }

  Future<Reservation> _postAction(
    int id,
    String action, {
    Map<String, dynamic>? body,
  }) async {
    final uri = Uri.parse('${ApiConfig.resourceBaseUrl}Reservations/$id/$action');
    final response = await http.post(
      uri,
      headers: createHeaders(),
      body: jsonEncode(body ?? {}),
    );
    validateResponse(response);
    return Reservation.fromJson(jsonDecode(response.body) as Map<String, dynamic>);
  }
}
