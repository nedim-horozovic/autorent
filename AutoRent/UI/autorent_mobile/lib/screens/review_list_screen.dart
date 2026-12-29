import 'package:autorent_mobile/models/review.dart';
import 'package:autorent_mobile/providers/review_provider.dart';
import 'package:autorent_mobile/screens/review_form_screen.dart';
import 'package:flutter/material.dart';
import 'package:provider/provider.dart';

class ReviewListScreen extends StatefulWidget {
  const ReviewListScreen({super.key});

  @override
  State<ReviewListScreen> createState() => _ReviewListScreenState();
}

class _ReviewListScreenState extends State<ReviewListScreen> {
  List<ReviewEligible> _eligible = [];
  List<Review> _reviews = [];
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
      final provider = context.read<ReviewProvider>();
      final eligible = await provider.getEligible();
      final reviews = await provider.getMine();
      if (!mounted) return;
      setState(() {
        _eligible = eligible;
        _reviews = reviews;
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

  Future<void> _openForm(ReviewEligible eligible) async {
    final refresh = await Navigator.of(context).push(
      MaterialPageRoute(
        builder: (context) => ReviewFormScreen(eligible: eligible),
      ),
    );
    if (refresh == 'reload') {
      await _load();
    }
  }

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      appBar: AppBar(title: const Text('Reviews')),
      body: _loading
          ? const Center(child: CircularProgressIndicator())
          : _error != null
              ? Center(child: Text(_error!))
              : RefreshIndicator(
                  onRefresh: _load,
                  child: ListView(
                    padding: const EdgeInsets.all(16),
                    children: [
                      const Text(
                        'Reviews are available only after a completed reservation.',
                      ),
                      const SizedBox(height: 16),
                      Text(
                        'Ready to review',
                        style: Theme.of(context)
                            .textTheme
                            .titleMedium
                            ?.copyWith(fontWeight: FontWeight.bold),
                      ),
                      const SizedBox(height: 8),
                      if (_eligible.isEmpty)
                        const Text('No completed reservations waiting for a review.')
                      else
                        ..._eligible.map(
                          (item) => Card(
                            child: ListTile(
                              title: Text(item.vehicleName ?? ''),
                              subtitle: Text(
                                'Eligible · Completed ${_formatDate(item.endAt)}',
                              ),
                              trailing: const Icon(Icons.chevron_right),
                              onTap: () => _openForm(item),
                            ),
                          ),
                        ),
                      const SizedBox(height: 24),
                      Text(
                        'Your reviews',
                        style: Theme.of(context)
                            .textTheme
                            .titleMedium
                            ?.copyWith(fontWeight: FontWeight.bold),
                      ),
                      const SizedBox(height: 8),
                      if (_reviews.isEmpty)
                        const Text('You have not submitted a review yet.')
                      else
                        ..._reviews.map(
                          (review) => Card(
                            child: ListTile(
                              title: Text(review.vehicleName ?? ''),
                              subtitle: Text(review.comment ?? ''),
                              trailing: Text('${review.rating ?? 0}/5'),
                            ),
                          ),
                        ),
                    ],
                  ),
                ),
    );
  }

  String _formatDate(String? value) {
    if (value == null || value.isEmpty) return '-';
    final parsed = DateTime.tryParse(value);
    if (parsed == null) return value;
    final local = parsed.toLocal();
    final month = local.month.toString().padLeft(2, '0');
    final day = local.day.toString().padLeft(2, '0');
    return '${local.year}-$month-$day';
  }
}
