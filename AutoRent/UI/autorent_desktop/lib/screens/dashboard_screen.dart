import 'package:autorent_desktop/models/dashboard.dart';
import 'package:autorent_desktop/providers/dashboard_provider.dart';
import 'package:autorent_desktop/screens/damage_reports/damage_report_details_screen.dart';
import 'package:autorent_desktop/screens/reservations/reservation_list_screen.dart';
import 'package:autorent_desktop/screens/user_details_screen.dart';
import 'package:autorent_desktop/screens/vehicles/vehicle_details_screen.dart';
import 'package:flutter/material.dart';
import 'package:provider/provider.dart';

class DashboardScreen extends StatefulWidget {
  const DashboardScreen({super.key});

  @override
  State<DashboardScreen> createState() => _DashboardScreenState();
}

class _DashboardScreenState extends State<DashboardScreen> {
  Dashboard? _dashboard;
  bool _loading = true;
  String? _error;

  @override
  void initState() {
    super.initState();
    _load();
  }

  Future<void> _load() async {
    setState(() {
      _loading = true;
      _error = null;
    });
    try {
      final dashboard = await context.read<DashboardProvider>().getDashboard();
      if (!mounted) return;
      setState(() {
        _dashboard = dashboard;
        _loading = false;
      });
    } catch (e) {
      if (!mounted) return;
      setState(() {
        _loading = false;
        _error = e.toString();
      });
    }
  }

  void _openAttention(DashboardAttention item) {
    if (item.type == 'Reservation') {
      Navigator.push(
        context,
        MaterialPageRoute(builder: (context) => const ReservationListScreen()),
      );
      return;
    }
    if (item.type == 'Service' && item.relatedId != null) {
      Navigator.push(
        context,
        MaterialPageRoute(
          builder: (context) => VehicleDetailsScreen(vehicleId: item.relatedId!),
        ),
      );
      return;
    }
    if (item.type == 'DamageReport') {
      Navigator.push(
        context,
        MaterialPageRoute(
          builder: (context) => DamageReportDetailsScreen(reportId: item.id),
        ),
      );
      return;
    }
    if (item.type == 'User') {
      Navigator.push(
        context,
        MaterialPageRoute(
          builder: (context) => UserDetailsScreen(userId: item.id),
        ),
      );
    }
  }

  @override
  Widget build(BuildContext context) {
    if (_loading) {
      return const Center(child: CircularProgressIndicator());
    }
    if (_error != null) {
      return Center(child: Text(_error!));
    }

    final dashboard = _dashboard!;
    final maxCount = dashboard.weekDays.fold<int>(
      1,
      (max, day) => day.reservationCount > max ? day.reservationCount : max,
    );

    return SingleChildScrollView(
      padding: const EdgeInsets.all(16),
      child: Column(
        crossAxisAlignment: CrossAxisAlignment.start,
        children: [
          Wrap(
            spacing: 12,
            runSpacing: 12,
            children: [
              _MetricCard(
                title: 'Fleet',
                value: '${dashboard.totalVehicles}',
                subtitle: '${dashboard.availableVehicles} available',
              ),
              _MetricCard(
                title: 'Active reservations',
                value: '${dashboard.activeReservations}',
                subtitle: '${dashboard.pickupsThisWeek} pickups this week',
              ),
              _MetricCard(
                title: 'Month revenue',
                value:
                    '${dashboard.monthRevenue.toStringAsFixed(2)} ${dashboard.currency}',
                subtitle: 'Completed reservations',
              ),
              _MetricCard(
                title: 'Open reports',
                value: '${dashboard.openReports}',
                subtitle: 'Waiting for review',
              ),
            ],
          ),
          const SizedBox(height: 20),
          Row(
            crossAxisAlignment: CrossAxisAlignment.start,
            children: [
              Expanded(
                child: Card(
                  child: Padding(
                    padding: const EdgeInsets.all(16),
                    child: Column(
                      crossAxisAlignment: CrossAxisAlignment.start,
                      children: [
                        const Text(
                          'Weekly overview',
                          style: TextStyle(
                            fontSize: 18,
                            fontWeight: FontWeight.bold,
                          ),
                        ),
                        const SizedBox(height: 16),
                        SizedBox(
                          height: 180,
                          child: Row(
                            crossAxisAlignment: CrossAxisAlignment.end,
                            children: dashboard.weekDays.map((day) {
                              final height =
                                  20 + (120 * day.reservationCount / maxCount);
                              return Expanded(
                                child: Padding(
                                  padding: const EdgeInsets.symmetric(
                                    horizontal: 6,
                                  ),
                                  child: Column(
                                    mainAxisAlignment: MainAxisAlignment.end,
                                    children: [
                                      Text('${day.reservationCount}'),
                                      const SizedBox(height: 4),
                                      Container(
                                        height: height,
                                        decoration: BoxDecoration(
                                          color: Theme.of(context)
                                              .colorScheme
                                              .primary,
                                          borderRadius:
                                              BorderRadius.circular(4),
                                        ),
                                      ),
                                      const SizedBox(height: 6),
                                      Text(day.label),
                                    ],
                                  ),
                                ),
                              );
                            }).toList(),
                          ),
                        ),
                      ],
                    ),
                  ),
                ),
              ),
              const SizedBox(width: 12),
              Expanded(
                child: Card(
                  child: Padding(
                    padding: const EdgeInsets.all(16),
                    child: Column(
                      crossAxisAlignment: CrossAxisAlignment.start,
                      children: [
                        const Text(
                          'Needs attention',
                          style: TextStyle(
                            fontSize: 18,
                            fontWeight: FontWeight.bold,
                          ),
                        ),
                        const SizedBox(height: 8),
                        if (dashboard.attentionItems.isEmpty)
                          const Padding(
                            padding: EdgeInsets.symmetric(vertical: 12),
                            child: Text('No items need attention'),
                          )
                        else
                          ...dashboard.attentionItems.map(
                            (item) => ListTile(
                              contentPadding: EdgeInsets.zero,
                              title: Text(item.title),
                              subtitle: Text(item.subtitle),
                              trailing: const Icon(Icons.chevron_right),
                              onTap: () => _openAttention(item),
                            ),
                          ),
                      ],
                    ),
                  ),
                ),
              ),
            ],
          ),
        ],
      ),
    );
  }
}

class _MetricCard extends StatelessWidget {
  final String title;
  final String value;
  final String subtitle;

  const _MetricCard({
    required this.title,
    required this.value,
    required this.subtitle,
  });

  @override
  Widget build(BuildContext context) {
    return SizedBox(
      width: 220,
      child: Card(
        child: Padding(
          padding: const EdgeInsets.all(16),
          child: Column(
            crossAxisAlignment: CrossAxisAlignment.start,
            children: [
              Text(title),
              const SizedBox(height: 8),
              Text(
                value,
                style: const TextStyle(
                  fontSize: 22,
                  fontWeight: FontWeight.bold,
                ),
              ),
              const SizedBox(height: 4),
              Text(subtitle),
            ],
          ),
        ),
      ),
    );
  }
}
