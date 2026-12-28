import 'package:autorent_mobile/models/payment.dart';
import 'package:autorent_mobile/providers/payment_provider.dart';
import 'package:flutter/material.dart';
import 'package:provider/provider.dart';
import 'package:webview_flutter/webview_flutter.dart';

class PayPalCheckoutScreen extends StatefulWidget {
  const PayPalCheckoutScreen({super.key, required this.checkout});

  final PaymentCheckout checkout;

  @override
  State<PayPalCheckoutScreen> createState() => _PayPalCheckoutScreenState();
}

class _PayPalCheckoutScreenState extends State<PayPalCheckoutScreen> {
  late final WebViewController _controller;
  bool _confirming = false;
  String? _error;

  @override
  void initState() {
    super.initState();
    _controller = WebViewController()
      ..setJavaScriptMode(JavaScriptMode.unrestricted)
      ..setNavigationDelegate(
        NavigationDelegate(
          onNavigationRequest: (request) {
            if (_isReturnUrl(request.url)) {
              _confirmPayment();
              return NavigationDecision.prevent;
            }
            if (_isCancelUrl(request.url)) {
              Navigator.of(context).pop(false);
              return NavigationDecision.prevent;
            }
            return NavigationDecision.navigate;
          },
        ),
      )
      ..loadRequest(Uri.parse(widget.checkout.approveUrl ?? ''));
  }

  bool _isReturnUrl(String url) {
    return url.startsWith('https://example.com/paypal/return');
  }

  bool _isCancelUrl(String url) {
    return url.startsWith('https://example.com/paypal/cancel');
  }

  Future<void> _confirmPayment() async {
    if (_confirming) return;
    final orderId = widget.checkout.orderId;
    if (orderId == null || orderId.isEmpty) {
      setState(() => _error = 'PayPal order id is missing.');
      return;
    }

    setState(() {
      _confirming = true;
      _error = null;
    });

    try {
      final result = await context.read<PaymentProvider>().confirm(orderId);
      if (!mounted) return;
      if (result.isPaid != true) {
        setState(() {
          _confirming = false;
          _error = 'The server did not confirm this payment.';
        });
        return;
      }
      Navigator.of(context).pop(true);
    } catch (e) {
      if (!mounted) return;
      setState(() {
        _confirming = false;
        _error = e.toString();
      });
    }
  }

  @override
  Widget build(BuildContext context) {
    return Scaffold(
      appBar: AppBar(
        title: const Text('PayPal'),
        leading: IconButton(
          icon: const Icon(Icons.close),
          onPressed: _confirming ? null : () => Navigator.of(context).pop(false),
        ),
      ),
      body: Column(
        children: [
          if (_confirming) const LinearProgressIndicator(),
          if (_error != null)
            Padding(
              padding: const EdgeInsets.all(12),
              child: Text(_error!, style: const TextStyle(color: Colors.red)),
            ),
          Expanded(child: WebViewWidget(controller: _controller)),
        ],
      ),
    );
  }
}
