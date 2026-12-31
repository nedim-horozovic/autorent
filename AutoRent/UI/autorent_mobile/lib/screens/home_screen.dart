import 'package:autorent_mobile/layouts/master_screen.dart';
import 'package:autorent_mobile/models/pickup_location.dart';
import 'package:autorent_mobile/models/vehicle.dart';
import 'package:autorent_mobile/models/vehicle_category.dart';
import 'package:autorent_mobile/models/vehicle_recommendation.dart';
import 'package:autorent_mobile/providers/auth_provider.dart';
import 'package:autorent_mobile/providers/pickup_location_provider.dart';
import 'package:autorent_mobile/providers/recommendation_provider.dart';
import 'package:autorent_mobile/providers/recommendation_signal_provider.dart';
import 'package:autorent_mobile/providers/vehicle_category_provider.dart';
import 'package:autorent_mobile/providers/vehicle_provider.dart';
import 'package:autorent_mobile/screens/damage_report_list_screen.dart';
import 'package:autorent_mobile/screens/favorites_screen.dart';
import 'package:autorent_mobile/screens/notification_list_screen.dart';
import 'package:autorent_mobile/screens/profile_screen.dart';
import 'package:autorent_mobile/screens/reservation_history_screen.dart';
import 'package:autorent_mobile/screens/review_list_screen.dart';
import 'package:autorent_mobile/screens/vehicle_details_screen.dart';
import 'package:autorent_mobile/screens/vehicle_image_thumb.dart';
import 'package:autorent_mobile/utils/session_navigator.dart';
import 'package:flutter/material.dart';
import 'package:provider/provider.dart';

class HomeScreen extends StatefulWidget {
  const HomeScreen({super.key});

  @override
  State<HomeScreen> createState() => _HomeScreenState();
}

class _HomeScreenState extends State<HomeScreen> {
  final TextEditingController _searchController = TextEditingController();
  final TextEditingController _minPriceController = TextEditingController();
  final TextEditingController _maxPriceController = TextEditingController();

  List<Vehicle> _vehicles = [];
  List<VehicleRecommendation> _recommendations = [];
  List<VehicleCategory> _categories = [];
  List<PickupLocation> _locations = [];
  bool _loading = true;
  String? _error;
  int? _categoryId;
  int? _pickupLocationId;
  bool _availableOnly = false;

  @override
  void initState() {
    super.initState();
    _loadFilters();
    _loadRecommendations();
    _loadVehicles();
  }

  @override
  void dispose() {
    _searchController.dispose();
    _minPriceController.dispose();
    _maxPriceController.dispose();
    super.dispose();
  }

  Future<void> _loadFilters() async {
    try {
      final categoryProvider = context.read<VehicleCategoryProvider>();
      final locationProvider = context.read<PickupLocationProvider>();
      final categories = await categoryProvider.get(
        filter: {'page': 1, 'pageSize': 100},
      );
      final locations = await locationProvider.get(
        filter: {'page': 1, 'pageSize': 100},
      );
      if (!mounted) return;
      setState(() {
        _categories = categories.items ?? [];
        _locations = locations.items ?? [];
      });
    } catch (e) {
      if (!mounted) return;
      setState(() => _error = e.toString());
    }
  }

  Future<void> _loadRecommendations() async {
    try {
      final recommendations =
          await context.read<RecommendationProvider>().getMine();
      if (!mounted) return;
      setState(() => _recommendations = recommendations);
    } catch (_) {
      if (!mounted) return;
      setState(() => _recommendations = []);
    }
  }

  Future<void> _loadVehicles() async {
    setState(() {
      _loading = true;
      _error = null;
    });

    try {
      final filter = <String, dynamic>{
        'page': 1,
        'pageSize': 50,
        'includeTotalCount': true,
      };
      final search = _searchController.text.trim();
      if (search.isNotEmpty) {
        filter['search'] = search;
      }
      if (_categoryId != null) {
        filter['categoryId'] = _categoryId;
      }
      if (_pickupLocationId != null) {
        filter['pickupLocationId'] = _pickupLocationId;
      }
      if (_availableOnly) {
        filter['status'] = 'Available';
      }

      final minPrice = double.tryParse(_minPriceController.text.trim());
      final maxPrice = double.tryParse(_maxPriceController.text.trim());
      if (minPrice != null) {
        filter['minDailyPrice'] = minPrice;
      }
      if (maxPrice != null) {
        filter['maxDailyPrice'] = maxPrice;
      }

      final vehicleProvider = context.read<VehicleProvider>();
      final signalProvider = context.read<RecommendationSignalProvider>();
      final result = await vehicleProvider.get(filter: filter);
      await _recordSignals(signalProvider, search);
      await _loadRecommendations();
      if (!mounted) return;
      setState(() {
        _vehicles = result.items ?? [];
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

  Future<void> _recordSignals(
    RecommendationSignalProvider signalProvider,
    String search,
  ) async {
    try {
      if (search.isNotEmpty) {
        await signalProvider.recordSearch(search);
      }
      if (_categoryId != null) {
        await signalProvider.recordCategoryView(_categoryId!);
      }
    } catch (_) {
    }
  }

  Future<void> _openFilters() async {
    await showModalBottomSheet<void>(
      context: context,
      isScrollControlled: true,
      builder: (sheetContext) {
        return Padding(
          padding: EdgeInsets.only(
            left: 16,
            right: 16,
            top: 16,
            bottom: MediaQuery.of(sheetContext).viewInsets.bottom + 16,
          ),
          child: StatefulBuilder(
            builder: (context, setSheetState) {
              return Column(
                mainAxisSize: MainAxisSize.min,
                crossAxisAlignment: CrossAxisAlignment.stretch,
                children: [
                  Text(
                    'Filters',
                    style: Theme.of(context).textTheme.titleLarge,
                  ),
                  const SizedBox(height: 12),
                  DropdownButtonFormField<int?>(
                    initialValue: _categoryId,
                    decoration: const InputDecoration(
                      labelText: 'Category',
                      border: OutlineInputBorder(),
                    ),
                    items: [
                      const DropdownMenuItem<int?>(
                        value: null,
                        child: Text('All categories'),
                      ),
                      ..._categories
                          .where((category) => category.id != null)
                          .map(
                            (category) => DropdownMenuItem<int?>(
                              value: category.id,
                              child: Text(category.name ?? ''),
                            ),
                          ),
                    ],
                    onChanged: (value) {
                      setSheetState(() => _categoryId = value);
                      setState(() => _categoryId = value);
                    },
                  ),
                  const SizedBox(height: 12),
                  DropdownButtonFormField<int?>(
                    initialValue: _pickupLocationId,
                    decoration: const InputDecoration(
                      labelText: 'Location',
                      border: OutlineInputBorder(),
                    ),
                    items: [
                      const DropdownMenuItem<int?>(
                        value: null,
                        child: Text('All locations'),
                      ),
                      ..._locations
                          .where((location) => location.id != null)
                          .map(
                            (location) => DropdownMenuItem<int?>(
                              value: location.id,
                              child: Text(
                                '${location.name ?? ''} (${location.cityName ?? ''})',
                              ),
                            ),
                          ),
                    ],
                    onChanged: (value) {
                      setSheetState(() => _pickupLocationId = value);
                      setState(() => _pickupLocationId = value);
                    },
                  ),
                  const SizedBox(height: 12),
                  SwitchListTile(
                    contentPadding: EdgeInsets.zero,
                    title: const Text('Available only'),
                    value: _availableOnly,
                    onChanged: (value) {
                      setSheetState(() => _availableOnly = value);
                      setState(() => _availableOnly = value);
                    },
                  ),
                  Row(
                    children: [
                      Expanded(
                        child: TextField(
                          controller: _minPriceController,
                          keyboardType: TextInputType.number,
                          decoration: const InputDecoration(
                            labelText: 'Min price',
                            border: OutlineInputBorder(),
                          ),
                        ),
                      ),
                      const SizedBox(width: 12),
                      Expanded(
                        child: TextField(
                          controller: _maxPriceController,
                          keyboardType: TextInputType.number,
                          decoration: const InputDecoration(
                            labelText: 'Max price',
                            border: OutlineInputBorder(),
                          ),
                        ),
                      ),
                    ],
                  ),
                  const SizedBox(height: 16),
                  FilledButton(
                    onPressed: () {
                      Navigator.pop(sheetContext);
                      _loadVehicles();
                    },
                    child: const Text('Apply filters'),
                  ),
                ],
              );
            },
          ),
        );
      },
    );
  }

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      appBar: AppBar(
        title: const Text('AutoRent'),
      ),
      drawer: Drawer(
        child: ListView(
          padding: EdgeInsets.zero,
          children: [
            const DrawerHeader(
              decoration: BoxDecoration(color: Colors.red),
              child: Text(
                'Menu',
                style: TextStyle(color: Colors.white, fontSize: 24),
              ),
            ),
            ListTile(
              leading: const Icon(Icons.home),
              title: const Text('Home'),
              onTap: () {
                Navigator.pop(context);
              },
            ),
            ListTile(
              leading: const Icon(Icons.favorite),
              title: const Text('Favorites'),
              onTap: () {
                Navigator.pop(context);
                Navigator.push(
                  context,
                  MaterialPageRoute(
                    builder: (context) => const FavoritesScreen(),
                  ),
                );
              },
            ),
            ListTile(
              leading: const Icon(Icons.event_note),
              title: const Text('My reservations'),
              onTap: () {
                Navigator.pop(context);
                Navigator.push(
                  context,
                  MaterialPageRoute(
                    builder: (context) => const ReservationHistoryScreen(),
                  ),
                );
              },
            ),
            ListTile(
              leading: const Icon(Icons.star_outline),
              title: const Text('Reviews'),
              onTap: () {
                Navigator.pop(context);
                Navigator.push(
                  context,
                  MaterialPageRoute(
                    builder: (context) => const ReviewListScreen(),
                  ),
                );
              },
            ),
            ListTile(
              leading: const Icon(Icons.report_problem_outlined),
              title: const Text('My reports'),
              onTap: () {
                Navigator.pop(context);
                Navigator.push(
                  context,
                  MaterialPageRoute(
                    builder: (context) => const DamageReportListScreen(),
                  ),
                );
              },
            ),
            ListTile(
              leading: const Icon(Icons.notifications_outlined),
              title: const Text('Notifications'),
              onTap: () {
                Navigator.pop(context);
                Navigator.push(
                  context,
                  MaterialPageRoute(
                    builder: (context) => const NotificationListScreen(),
                  ),
                );
              },
            ),
            ListTile(
              leading: const Icon(Icons.account_circle),
              title: const Text('Profile'),
              onTap: () {
                Navigator.push(
                  context,
                  MaterialPageRoute(
                    builder: (context) => const MasterScreen(
                      title: 'Profile',
                      child: ProfileScreen(),
                    ),
                  ),
                );
              },
            ),
            ListTile(
              leading: const Icon(Icons.logout),
              title: const Text('Logout'),
              onTap: () async {
                await context.read<AuthProvider>().logout();
                SessionNavigator.returnToLogin();
              },
            ),
          ],
        ),
      ),
      body: Column(
        children: [
          Padding(
            padding: const EdgeInsets.fromLTRB(16, 16, 16, 8),
            child: Row(
              children: [
                Expanded(
                  child: TextField(
                    controller: _searchController,
                    decoration: const InputDecoration(
                      labelText: 'Search by name',
                      prefixIcon: Icon(Icons.search),
                      border: OutlineInputBorder(),
                    ),
                    onSubmitted: (_) => _loadVehicles(),
                  ),
                ),
                const SizedBox(width: 8),
                IconButton.filled(
                  tooltip: 'Search',
                  onPressed: _loadVehicles,
                  icon: const Icon(Icons.search),
                ),
                IconButton(
                  tooltip: 'Filters',
                  onPressed: _openFilters,
                  icon: const Icon(Icons.tune),
                ),
              ],
            ),
          ),
          if (_recommendations.isNotEmpty) _buildRecommendations(),
          Expanded(child: _buildBody()),
        ],
      ),
    );
  }

  Widget _buildRecommendations() {
    return Column(
      crossAxisAlignment: CrossAxisAlignment.start,
      children: [
        const Padding(
          padding: EdgeInsets.fromLTRB(16, 4, 16, 8),
          child: Text(
            'Recommended',
            style: TextStyle(fontSize: 18, fontWeight: FontWeight.bold),
          ),
        ),
        SizedBox(
          height: 292,
          child: ListView.builder(
            scrollDirection: Axis.horizontal,
            padding: const EdgeInsets.fromLTRB(16, 0, 16, 8),
            itemCount: _recommendations.length,
            itemBuilder: (context, index) {
              final recommendation = _recommendations[index];
              return SizedBox(
                width: 220,
                child: Card(
                  clipBehavior: Clip.antiAlias,
                  margin: const EdgeInsets.only(right: 12),
                  child: InkWell(
                    onTap: recommendation.vehicleId == null
                        ? null
                        : () {
                            Navigator.push(
                              context,
                              MaterialPageRoute(
                                builder: (context) => VehicleDetailsScreen(
                                  vehicleId: recommendation.vehicleId!,
                                ),
                              ),
                            );
                          },
                    child: Column(
                      crossAxisAlignment: CrossAxisAlignment.start,
                      children: [
                        VehicleImageThumb(
                          vehicleId: recommendation.vehicleId,
                          imageId: recommendation.primaryImageId,
                          height: 100,
                        ),
                        Padding(
                          padding: const EdgeInsets.all(10),
                          child: Column(
                            crossAxisAlignment: CrossAxisAlignment.start,
                            children: [
                              Text(
                                recommendation.vehicleName ?? '',
                                maxLines: 1,
                                overflow: TextOverflow.ellipsis,
                                style: const TextStyle(
                                  fontSize: 16,
                                  fontWeight: FontWeight.bold,
                                ),
                              ),
                              const SizedBox(height: 2),
                              Text(
                                recommendation.categoryName ?? '',
                                maxLines: 1,
                                overflow: TextOverflow.ellipsis,
                              ),
                              const SizedBox(height: 2),
                              Text(
                                '${recommendation.dailyPrice?.toStringAsFixed(2) ?? '0.00'} ${recommendation.currency ?? 'EUR'} / day',
                              ),
                              const SizedBox(height: 2),
                              Text(
                                recommendation.status == 'InService'
                                    ? 'In service'
                                    : (recommendation.status ?? ''),
                              ),
                              const SizedBox(height: 4),
                              Text(
                                recommendation.reason ?? '',
                                maxLines: 2,
                                overflow: TextOverflow.ellipsis,
                                style: TextStyle(
                                  color: Theme.of(context).colorScheme.primary,
                                ),
                              ),
                            ],
                          ),
                        ),
                      ],
                    ),
                  ),
                ),
              );
            },
          ),
        ),
      ],
    );
  }

  Widget _buildBody() {
    if (_loading) {
      return const Center(child: CircularProgressIndicator());
    }
    if (_error != null) {
      return Center(child: Text(_error!));
    }
    if (_vehicles.isEmpty) {
      return const Center(child: Text('No vehicles found'));
    }

    return ListView.builder(
      padding: const EdgeInsets.fromLTRB(16, 8, 16, 16),
      itemCount: _vehicles.length,
      itemBuilder: (context, index) {
        final vehicle = _vehicles[index];
        return Card(
          clipBehavior: Clip.antiAlias,
          margin: const EdgeInsets.only(bottom: 12),
          child: InkWell(
            onTap: vehicle.id == null
                ? null
                : () {
                    Navigator.push(
                      context,
                      MaterialPageRoute(
                        builder: (context) => VehicleDetailsScreen(
                          vehicleId: vehicle.id!,
                        ),
                      ),
                    );
                  },
            child: Column(
              crossAxisAlignment: CrossAxisAlignment.start,
              children: [
                VehicleImageThumb(
                  vehicleId: vehicle.id,
                  imageId: vehicle.primaryImageId,
                ),
                Padding(
                  padding: const EdgeInsets.all(12),
                  child: Column(
                    crossAxisAlignment: CrossAxisAlignment.start,
                    children: [
                      Text(
                        vehicle.name ?? '',
                        style: const TextStyle(
                          fontSize: 18,
                          fontWeight: FontWeight.bold,
                        ),
                      ),
                      const SizedBox(height: 4),
                      Text(vehicle.categoryName ?? ''),
                      const SizedBox(height: 4),
                      Text(
                        '${vehicle.dailyPrice?.toStringAsFixed(2) ?? '0.00'} ${vehicle.currency ?? 'EUR'} / day',
                      ),
                      const SizedBox(height: 4),
                      Text(
                        vehicle.status == 'InService'
                            ? 'In service'
                            : (vehicle.status ?? ''),
                      ),
                    ],
                  ),
                ),
              ],
            ),
          ),
        );
      },
    );
  }
}
