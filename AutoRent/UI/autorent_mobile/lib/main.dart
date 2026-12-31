import 'package:autorent_mobile/providers/auth_provider.dart';
import 'package:autorent_mobile/providers/city_provider.dart';
import 'package:autorent_mobile/providers/damage_report_provider.dart';
import 'package:autorent_mobile/providers/favorite_provider.dart';
import 'package:autorent_mobile/providers/notification_provider.dart';
import 'package:autorent_mobile/providers/payment_provider.dart';
import 'package:autorent_mobile/providers/pickup_location_provider.dart';
import 'package:autorent_mobile/providers/recommendation_provider.dart';
import 'package:autorent_mobile/providers/recommendation_signal_provider.dart';
import 'package:autorent_mobile/providers/reservation_provider.dart';
import 'package:autorent_mobile/providers/review_provider.dart';
import 'package:autorent_mobile/providers/user_provider.dart';
import 'package:autorent_mobile/providers/vehicle_category_provider.dart';
import 'package:autorent_mobile/providers/vehicle_provider.dart';
import 'package:autorent_mobile/screens/login_screen.dart';
import 'package:autorent_mobile/utils/session_navigator.dart';
import 'package:flutter/material.dart';
import 'package:provider/provider.dart';

void main() {
  runApp(
    MultiProvider(
      providers: [
        ChangeNotifierProvider(create: (_)=> AuthProvider()),
        ChangeNotifierProvider(create: (_)=> UserProvider()),
        ChangeNotifierProvider(create: (_)=> CityProvider()),
        ChangeNotifierProvider(create: (_)=> VehicleProvider()),
        ChangeNotifierProvider(create: (_)=> VehicleCategoryProvider()),
        ChangeNotifierProvider(create: (_)=> PickupLocationProvider()),
        ChangeNotifierProvider(create: (_)=> FavoriteProvider()),
        ChangeNotifierProvider(create: (_)=> RecommendationSignalProvider()),
        ChangeNotifierProvider(create: (_)=> RecommendationProvider()),
        ChangeNotifierProvider(create: (_)=> ReservationProvider()),
        ChangeNotifierProvider(create: (_)=> PaymentProvider()),
        ChangeNotifierProvider(create: (_)=> DamageReportProvider()),
        ChangeNotifierProvider(create: (_)=> ReviewProvider()),
        ChangeNotifierProvider(create: (_)=> NotificationProvider()),
      ],
      child: const MyApp()));
}

class MyApp extends StatelessWidget {
  const MyApp({super.key});

  @override
  Widget build(BuildContext context) {
    return MaterialApp(
      navigatorKey: SessionNavigator.key,
      title: 'AutoRent Mobile',
      theme: ThemeData(
        colorScheme: ColorScheme.fromSeed(
          seedColor: Colors.blue,
          primary: Colors.red,
        ),
      ),
      home: LoginPage(),
    );
  }
}
