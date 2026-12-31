import 'package:flutter/material.dart';
import 'package:provider/provider.dart';

import '../main.dart';
import '../providers/auth_provider.dart';
import '../screens/codebooks/codebook_pages.dart';
import '../screens/damage_reports/damage_report_list_screen.dart';
import '../screens/dashboard_screen.dart';
import '../screens/reports_screen.dart';
import '../screens/service_records/service_record_list_screen.dart';
import '../screens/reservations/reservation_list_screen.dart';
import '../screens/user_list.dart';
import '../screens/vehicles/vehicle_list_screen.dart';
import '../utils/utils_widgets.dart';

class MasterScreen extends StatefulWidget {
  const MasterScreen({super.key, required this.child, required this.title});
  final Widget child;
  final String title;

  @override
  State<MasterScreen> createState() => _MasterScreenState();
}

class _MasterScreenState extends State<MasterScreen> {
  @override
  Widget build(BuildContext context) {
    return Scaffold(
      appBar: AppBar(
        title: Text(widget.title),
        centerTitle: true,
      ),
      drawer: Drawer(
        child: ListView(
          padding: EdgeInsets.zero,
          children: [
            DrawerHeader(
              decoration: BoxDecoration(
                color: Colors.blue,
              ),
              child: Text(
                'Menu',
                style: TextStyle(
                  color: Colors.white,
                  fontSize: 24,
                ),
              ),
            ),
            ListTile(
              leading: Icon(Icons.home),
              title: Text('Dashboard'),
              onTap: () {
                Navigator.push(context, MaterialPageRoute(builder: (context)=> MasterScreen(title: "Dashboard", child: DashboardScreen())));
              },
            ),
            ListTile(
              leading: Icon(Icons.people),
              title: Text('Users'),
              onTap: () {
                Navigator.push(context, MaterialPageRoute(builder: (context) => UserList()));
              },
            ),
            ListTile(
              leading: Icon(Icons.directions_car),
              title: Text('Fleet'),
              onTap: () {
                Navigator.push(context, MaterialPageRoute(builder: (context) => VehicleListScreen()));
              },
            ),
            ListTile(
              leading: Icon(Icons.event_note),
              title: Text('Reservations'),
              onTap: () {
                Navigator.push(context, MaterialPageRoute(builder: (context) => ReservationListScreen()));
              },
            ),
            ListTile(
              leading: Icon(Icons.report_problem_outlined),
              title: Text('Damage reports'),
              onTap: () {
                Navigator.push(context, MaterialPageRoute(builder: (context) => DamageReportListScreen()));
              },
            ),
            ListTile(
              leading: Icon(Icons.bar_chart),
              title: Text('Reports'),
              onTap: () {
                Navigator.push(context, MaterialPageRoute(builder: (context) => MasterScreen(title: 'Reports', child: ReportsScreen())));
              },
            ),
            ListTile(
              leading: Icon(Icons.build_outlined),
              title: Text('Service log'),
              onTap: () {
                Navigator.push(context, MaterialPageRoute(builder: (context) => ServiceRecordListScreen()));
              },
            ),
            ListTile(
              leading: Icon(Icons.public),
              title: Text('Countries'),
              onTap: () {
                Navigator.push(context, MaterialPageRoute(builder: (context) => CountryListScreen()));
              },
            ),
            ListTile(
              leading: Icon(Icons.location_city),
              title: Text('Cities'),
              onTap: () {
                Navigator.push(context, MaterialPageRoute(builder: (context) => CityListScreen()));
              },
            ),
            ListTile(
              leading: Icon(Icons.category_outlined),
              title: Text('Categories'),
              onTap: () {
                Navigator.push(context, MaterialPageRoute(builder: (context) => VehicleCategoryListScreen()));
              },
            ),
            ListTile(
              leading: Icon(Icons.local_gas_station_outlined),
              title: Text('Fuel Types'),
              onTap: () {
                Navigator.push(context, MaterialPageRoute(builder: (context) => FuelTypeListScreen()));
              },
            ),
            ListTile(
              leading: Icon(Icons.settings_outlined),
              title: Text('Transmission Types'),
              onTap: () {
                Navigator.push(context, MaterialPageRoute(builder: (context) => TransmissionTypeListScreen()));
              },
            ),
            ListTile(
              leading: Icon(Icons.place_outlined),
              title: Text('Pickup Locations'),
              onTap: () {
                Navigator.push(context, MaterialPageRoute(builder: (context) => PickupLocationListScreen()));
              },
            ),
            ListTile(
              leading: Icon(Icons.logout),
              title: Text('Logout'),
              onTap: () {
                  showDialog(
                    context: context, builder: (BuildContext context) => AlertDialog(
                      title: Text("Logout"),
                      content: Text("Are you sure you want to logout?"),
                      actions: [
                        TextButton(
                          onPressed: (() {
                            Navigator.pop(context);
                          }),
                          child: Text("Cancel"),
                        ),
                        TextButton(
                          onPressed: () async {
                            try {
                              AuthProvider authProvider = context
                                  .read<AuthProvider>();

                              await authProvider.logout();

                              Navigator.pushAndRemoveUntil(
                                context,
                                MaterialPageRoute(builder: (_) => LoginScreen()),
                                (route) => false,
                              );
                            } catch (e) {
                              alertBoxMoveBack(context, "Error", e.toString());
                            }
                          },
                          child: Text("Yes"),
                        ),
                      ],
                    ));
              },
            ),
          ],
        ),
      ),
      body: widget.child,
      );
  }
}
