import 'dart:convert';

import 'package:autorent_desktop/layouts/master_screen.dart';
import 'package:autorent_desktop/models/reservation.dart';
import 'package:autorent_desktop/models/review.dart';
import 'package:autorent_desktop/models/user.dart';
import 'package:autorent_desktop/providers/reservation_provider.dart';
import 'package:autorent_desktop/providers/review_provider.dart';
import 'package:autorent_desktop/providers/user_provider.dart';
import 'package:autorent_desktop/utils/utils_widgets.dart';
import 'package:flutter/material.dart';
import 'package:provider/provider.dart';

class UserDetailsScreen extends StatefulWidget {
  final int userId;

  const UserDetailsScreen({super.key, required this.userId});

  @override
  State<UserDetailsScreen> createState() => _UserDetailsScreenState();
}

class _UserDetailsScreenState extends State<UserDetailsScreen> {
  late UserProvider _userProvider;
  late ReservationProvider _reservationProvider;
  late ReviewProvider _reviewProvider;
  User? _user;
  List<Reservation> _reservations = [];
  List<Review> _reviews = [];
  bool _loading = true;

  @override
  void initState() {
    super.initState();
    _userProvider = context.read<UserProvider>();
    _reservationProvider = context.read<ReservationProvider>();
    _reviewProvider = context.read<ReviewProvider>();
    _load();
  }

  Future<void> _load() async {
    setState(() => _loading = true);
    try {
      final user = await _userProvider.getById(widget.userId);
      final reservations = await _reservationProvider.get(
            filter: {
              'userId': widget.userId,
              'page': 1,
              'pageSize': 50,
              'includeTotalCount': true,
            },
          );
      final reviews = await _reviewProvider.get(
            filter: {
              'userId': widget.userId,
              'page': 1,
              'pageSize': 50,
              'includeTotalCount': true,
            },
          );
      if (!mounted) return;
      setState(() {
        _user = user;
        _reservations = reservations.items ?? [];
        _reviews = reviews.items ?? [];
        _loading = false;
      });
    } on Exception catch (e) {
      if (!mounted) return;
      setState(() => _loading = false);
      alertBox(context, 'Error', e.toString());
    }
  }

  @override
  Widget build(BuildContext context) {
    final theme = Theme.of(context);
    final user = _user;
    final fullName =
        '${user?.firstName ?? ''} ${user?.lastName ?? ''}'.trim();

    return MasterScreen(
      title: 'User details',
      child: _loading
          ? const Center(child: CircularProgressIndicator())
          : user == null
              ? const Center(child: Text('User was not found.'))
              : SingleChildScrollView(
                  padding: const EdgeInsets.all(24),
                  child: Column(
                    crossAxisAlignment: CrossAxisAlignment.start,
                    children: [
                      OutlinedButton.icon(
                        onPressed: () => Navigator.of(context).pop(),
                        icon: const Icon(Icons.arrow_back),
                        label: const Text('Back'),
                      ),
                      const SizedBox(height: 20),
                      _buildProfileCard(theme, user, fullName),
                      const SizedBox(height: 20),
                      _buildReservationsCard(theme),
                      const SizedBox(height: 20),
                      _buildReviewsCard(theme),
                    ],
                  ),
                ),
    );
  }

  Widget _buildProfileCard(ThemeData theme, User user, String fullName) {
    final hasImage = user.profileImageBase64 != null &&
        user.profileImageBase64!.isNotEmpty;

    return Card(
      elevation: 2,
      shape: RoundedRectangleBorder(borderRadius: BorderRadius.circular(12)),
      child: Padding(
        padding: const EdgeInsets.all(20),
        child: Row(
          crossAxisAlignment: CrossAxisAlignment.start,
          children: [
            CircleAvatar(
              radius: 42,
              backgroundColor: theme.colorScheme.primaryContainer,
              backgroundImage: hasImage
                  ? MemoryImage(base64Decode(user.profileImageBase64!))
                  : null,
              child: hasImage
                  ? null
                  : Text(
                      _initials(user.firstName, user.lastName),
                      style: TextStyle(
                        fontSize: 22,
                        fontWeight: FontWeight.bold,
                        color: theme.colorScheme.onPrimaryContainer,
                      ),
                    ),
            ),
            const SizedBox(width: 20),
            Expanded(
              child: Column(
                crossAxisAlignment: CrossAxisAlignment.start,
                children: [
                  Text(
                    fullName.isEmpty ? 'User' : fullName,
                    style: theme.textTheme.headlineSmall
                        ?.copyWith(fontWeight: FontWeight.bold),
                  ),
                  const SizedBox(height: 12),
                  _infoRow('Username', user.username),
                  _infoRow('Email', user.email),
                  _infoRow('Phone', user.phoneNumber),
                  _infoRow('City', user.cityName),
                  _infoRow('Role', user.role),
                  _infoRow(
                    'Status',
                    (user.isActive ?? false) ? 'Active' : 'Inactive',
                  ),
                ],
              ),
            ),
          ],
        ),
      ),
    );
  }

  Widget _infoRow(String label, String? value) {
    return Padding(
      padding: const EdgeInsets.only(bottom: 6),
      child: Row(
        children: [
          SizedBox(
            width: 110,
            child: Text(
              label,
              style: const TextStyle(fontWeight: FontWeight.w600),
            ),
          ),
          Expanded(
            child: Text(value == null || value.isEmpty ? '—' : value),
          ),
        ],
      ),
    );
  }

  Widget _buildReservationsCard(ThemeData theme) {
    return Card(
      elevation: 2,
      shape: RoundedRectangleBorder(borderRadius: BorderRadius.circular(12)),
      clipBehavior: Clip.antiAlias,
      child: Padding(
        padding: const EdgeInsets.all(20),
        child: Column(
          crossAxisAlignment: CrossAxisAlignment.start,
          children: [
            Text(
              'Reservation history',
              style: theme.textTheme.titleMedium
                  ?.copyWith(fontWeight: FontWeight.bold),
            ),
            const SizedBox(height: 12),
            if (_reservations.isEmpty)
              Text(
                'This user has no reservations.',
                style: theme.textTheme.bodyMedium
                    ?.copyWith(color: theme.colorScheme.outline),
              )
            else
              SingleChildScrollView(
                scrollDirection: Axis.horizontal,
                child: DataTable(
                  columns: const [
                    DataColumn(label: Text('Vehicle')),
                    DataColumn(label: Text('Pickup')),
                    DataColumn(label: Text('Start')),
                    DataColumn(label: Text('End')),
                    DataColumn(label: Text('Total')),
                    DataColumn(label: Text('Status')),
                  ],
                  rows: _reservations.map((reservation) {
                    final total = reservation.totalPrice == null
                        ? '—'
                        : '${reservation.totalPrice!.toStringAsFixed(2)} ${reservation.currency ?? 'EUR'}';
                    return DataRow(
                      cells: [
                        DataCell(Text(reservation.vehicleName ?? '—')),
                        DataCell(Text(reservation.pickupLocationName ?? '—')),
                        DataCell(Text(_formatDate(reservation.startAt))),
                        DataCell(Text(_formatDate(reservation.endAt))),
                        DataCell(Text(total)),
                        DataCell(Text(reservation.status ?? '—')),
                      ],
                    );
                  }).toList(),
                ),
              ),
          ],
        ),
      ),
    );
  }

  Widget _buildReviewsCard(ThemeData theme) {
    return Card(
      elevation: 2,
      shape: RoundedRectangleBorder(borderRadius: BorderRadius.circular(12)),
      clipBehavior: Clip.antiAlias,
      child: Padding(
        padding: const EdgeInsets.all(20),
        child: Column(
          crossAxisAlignment: CrossAxisAlignment.start,
          children: [
            Text(
              'Reviews',
              style: theme.textTheme.titleMedium
                  ?.copyWith(fontWeight: FontWeight.bold),
            ),
            const SizedBox(height: 12),
            if (_reviews.isEmpty)
              Text(
                'This user has no reviews.',
                style: theme.textTheme.bodyMedium
                    ?.copyWith(color: theme.colorScheme.outline),
              )
            else
              SingleChildScrollView(
                scrollDirection: Axis.horizontal,
                child: DataTable(
                  columns: const [
                    DataColumn(label: Text('Vehicle')),
                    DataColumn(label: Text('Rating')),
                    DataColumn(label: Text('Comment')),
                    DataColumn(label: Text('Date')),
                  ],
                  rows: _reviews.map((review) {
                    return DataRow(
                      cells: [
                        DataCell(Text(review.vehicleName ?? '—')),
                        DataCell(Text('${review.rating ?? 0}/5')),
                        DataCell(
                          SizedBox(
                            width: 280,
                            child: Text(
                              review.comment ?? '—',
                              overflow: TextOverflow.ellipsis,
                            ),
                          ),
                        ),
                        DataCell(Text(_formatDate(review.createdAt))),
                      ],
                    );
                  }).toList(),
                ),
              ),
          ],
        ),
      ),
    );
  }

  String _formatDate(String? value) {
    if (value == null || value.isEmpty) return '—';
    final parsed = DateTime.tryParse(value);
    if (parsed == null) return value;
    final local = parsed.toLocal();
    final month = local.month.toString().padLeft(2, '0');
    final day = local.day.toString().padLeft(2, '0');
    final hour = local.hour.toString().padLeft(2, '0');
    final minute = local.minute.toString().padLeft(2, '0');
    return '${local.year}-$month-$day $hour:$minute';
  }

  String _initials(String? first, String? last) {
    final f = (first?.isNotEmpty == true) ? first![0].toUpperCase() : '';
    final l = (last?.isNotEmpty == true) ? last![0].toUpperCase() : '';
    return '$f$l';
  }
}
