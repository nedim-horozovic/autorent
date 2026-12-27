import 'dart:convert';

import 'package:autorent_mobile/models/reservation.dart';
import 'package:autorent_mobile/providers/auth_provider.dart';
import 'package:autorent_mobile/utils/api_client_exception.dart';
import 'package:autorent_mobile/utils/api_config.dart';
import 'package:flutter/foundation.dart';
import 'package:http/http.dart' as http;

class ReservationProvider with ChangeNotifier {
  Future<List<Reservation>> getMine() async {
    final uri = Uri.parse('${ApiConfig.resourceBaseUrl}Reservations/mine');
    final response = await http.get(uri, headers: _headers());
    _validate(response);
    final data = jsonDecode(response.body) as List<dynamic>;
    return data
        .map((item) => Reservation.fromJson(item as Map<String, dynamic>))
        .toList();
  }

  Future<Reservation> getById(int id) async {
    final uri = Uri.parse('${ApiConfig.resourceBaseUrl}Reservations/$id');
    final response = await http.get(uri, headers: _headers());
    _validate(response);
    return Reservation.fromJson(jsonDecode(response.body) as Map<String, dynamic>);
  }

  Future<ReservationQuote> getQuote({
    required int vehicleId,
    required DateTime startAt,
    required DateTime endAt,
  }) async {
    final uri = Uri.parse('${ApiConfig.resourceBaseUrl}Reservations/quote').replace(
      queryParameters: {
        'vehicleId': vehicleId.toString(),
        'startAt': startAt.toIso8601String(),
        'endAt': endAt.toIso8601String(),
      },
    );
    final response = await http.get(uri, headers: _headers());
    _validate(response);
    return ReservationQuote.fromJson(
      jsonDecode(response.body) as Map<String, dynamic>,
    );
  }

  Future<Reservation> create({
    required int vehicleId,
    required DateTime startAt,
    required DateTime endAt,
    required int pickupLocationId,
  }) async {
    final uri = Uri.parse('${ApiConfig.resourceBaseUrl}Reservations');
    final response = await http.post(
      uri,
      headers: _headers(),
      body: jsonEncode({
        'vehicleId': vehicleId,
        'startAt': startAt.toIso8601String(),
        'endAt': endAt.toIso8601String(),
        'pickupLocationId': pickupLocationId,
      }),
    );
    _validate(response);
    return Reservation.fromJson(jsonDecode(response.body) as Map<String, dynamic>);
  }

  Future<Reservation> cancel(int id) async {
    final uri = Uri.parse('${ApiConfig.resourceBaseUrl}Reservations/$id/cancel');
    final response = await http.post(
      uri,
      headers: _headers(),
      body: jsonEncode({}),
    );
    _validate(response);
    return Reservation.fromJson(jsonDecode(response.body) as Map<String, dynamic>);
  }

  Map<String, String> _headers() {
    return {
      'Content-Type': 'application/json',
      'Authorization': 'Bearer ${AuthProvider.accesstoken ?? ''}',
    };
  }

  void _validate(http.Response response) {
    if (response.statusCode < 299) {
      return;
    }
    if (response.statusCode == 401) {
      AuthProvider.expireSession();
      throw ApiClientException(
        'Your session has expired. Please sign in again.',
      );
    }

    final parsed = ApiErrorParser.messageFromBody(response.body);
    if (response.statusCode >= 500) {
      throw ApiClientException(
        parsed ?? 'Server error. Please try again later.',
      );
    }

    throw ApiClientException(
      parsed ?? 'Request could not be completed. Please try again.',
    );
  }
}
