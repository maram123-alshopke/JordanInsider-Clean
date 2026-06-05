(function () {
    const lang = document.documentElement.lang || "en";
    if (lang === "en") return;

    const dictionary = {
        ar: {
            "Add Destination": "إضافة وجهة",
            "Iconic Destinations": "وجهات مميزة",
            "Explore Jordan through trusted traveler experiences and AI-moderated comments.": "استكشف الأردن من خلال تجارب موثوقة وتعليقات يراجعها الذكاء الاصطناعي.",
            "All": "الكل",
            "History": "تاريخ",
            "Nature": "طبيعة",
            "Relax": "استجمام",
            "Traveler Experiences": "تجارب المسافرين",
            "No approved comments yet.": "لا توجد تعليقات معتمدة بعد.",
            "Share Experience": "شارك تجربتك",
            "Report": "إبلاغ",
            "Your name": "اسمك",
            "Share a useful and respectful experience...": "شارك تجربة مفيدة ومحترمة...",
            "Image URL (optional)": "رابط صورة اختياري",
            "Book a Local Captain": "احجز سائقاً محلياً",
            "Edit Booking": "تعديل الحجز",
            "Booking Details": "تفاصيل الحجز",
            "Choose Captain": "اختر السائق",
            "Customer Name": "اسم العميل",
            "Trip Date": "تاريخ الرحلة",
            "Passengers": "عدد الركاب",
            "Status": "الحالة",
            "Pickup Location": "مكان الانطلاق",
            "Contact Info": "معلومات التواصل",
            "Trip Price (JOD)": "سعر الرحلة (دينار)",
            "Platform Commission 10%": "عمولة المنصة 10%",
            "Required Deposit 20%": "العربون المطلوب 20%",
            "Payment Reference": "مرجع الدفع",
            "Notes": "ملاحظات",
            "Update": "تحديث",
            "Cancel": "إلغاء",
            "Back": "رجوع",
            "Group Travel Opportunities": "فرص السفر الجماعي",
            "Add Group Travel": "إضافة رحلة جماعية",
            "View and Book": "عرض وحجز",
            "Languages": "اللغات",
            "Request Booking": "طلب حجز",
            "Send Request": "إرسال الطلب",
            "Currency Exchange": "صرف العملات",
            "Nearby Currency Exchange": "مكاتب صرافة قريبة",
            "Search": "بحث",
            "Rewards": "النقاط",
            "Your Rewards": "نقاطك",
            "Point History": "سجل النقاط",
            "Leaderboard": "المتصدرون",
            "Trusted Destination Ranking": "ترتيب الوجهات الموثوق",
            "Open": "مفتوح",
            "Closed": "مغلق",
            "Sign In": "تسجيل الدخول",
            "Logout": "تسجيل الخروج"
            , "Pay by Card": "ادفع بالبطاقة"
            , "Payment Method": "طريقة الدفع"
            , "Cash / Manual payment": "نقداً / دفع يدوي"
            , "Card payment through Stripe Checkout": "دفع بالبطاقة عبر Stripe Checkout"
            , "If you choose card, submit the booking first, then pay securely from the booking details page.": "إذا اخترت البطاقة، أرسل الحجز أولاً ثم ادفع بأمان من صفحة تفاصيل الحجز."
            , "Card payment completed successfully.": "تم الدفع بالبطاقة بنجاح."
            , "Captain": "السائق"
            , "Created": "تاريخ الإنشاء"
            , "Deposit": "العربون"
            , "Platform Commission": "عمولة المنصة"
            , "Refund Status": "حالة الاسترداد"
            , "Cancellation Policy": "سياسة الإلغاء"
            , "Delete": "حذف"
            , "Details": "تفاصيل"
            , "Book": "احجز"
            , "Edit": "تعديل"
            , "Safe & Verified": "آمن وموثق"
            , "Hidden Spots": "أماكن مخفية"
            , "Door to Door": "من الباب إلى الباب"
            , "Meet Our Captains": "تعرف على السائقين"
            , "Trusted local drivers and guides across Jordan.": "سائقون ومرشدون محليون موثوقون في الأردن."
            , "Starting Trip Price (JOD)": "سعر الرحلة الابتدائي (دينار)"
            , "Starting Trip Price": "سعر الرحلة الابتدائي"
            , "From": "من"
            , "JOD / trip": "دينار / رحلة"
            , "Upload image from your computer": "ارفع صورة من جهازك"
        },
        fr: {
            "Add Destination": "Ajouter une destination",
            "Iconic Destinations": "Destinations emblématiques",
            "Explore Jordan through trusted traveler experiences and AI-moderated comments.": "Explorez la Jordanie avec des expériences fiables et des commentaires modérés par IA.",
            "All": "Tous",
            "History": "Histoire",
            "Nature": "Nature",
            "Relax": "Détente",
            "Traveler Experiences": "Expériences des voyageurs",
            "No approved comments yet.": "Aucun commentaire approuvé pour le moment.",
            "Share Experience": "Partager l'expérience",
            "Report": "Signaler",
            "Your name": "Votre nom",
            "Share a useful and respectful experience...": "Partagez une expérience utile et respectueuse...",
            "Image URL (optional)": "URL de l'image (optionnel)",
            "Book a Local Captain": "Réserver un chauffeur local",
            "Edit Booking": "Modifier la réservation",
            "Booking Details": "Détails de la réservation",
            "Choose Captain": "Choisir un chauffeur",
            "Customer Name": "Nom du client",
            "Trip Date": "Date du voyage",
            "Passengers": "Passagers",
            "Status": "Statut",
            "Pickup Location": "Lieu de départ",
            "Contact Info": "Contact",
            "Trip Price (JOD)": "Prix du voyage (JOD)",
            "Platform Commission 10%": "Commission plateforme 10%",
            "Required Deposit 20%": "Acompte requis 20%",
            "Payment Reference": "Référence de paiement",
            "Notes": "Notes",
            "Update": "Mettre à jour",
            "Cancel": "Annuler",
            "Back": "Retour",
            "Group Travel Opportunities": "Voyages de groupe",
            "Add Group Travel": "Ajouter un voyage de groupe",
            "View and Book": "Voir et réserver",
            "Languages": "Langues",
            "Request Booking": "Demander une réservation",
            "Send Request": "Envoyer la demande",
            "Currency Exchange": "Bureau de change",
            "Nearby Currency Exchange": "Bureaux de change proches",
            "Search": "Rechercher",
            "Rewards": "Récompenses",
            "Your Rewards": "Vos récompenses",
            "Point History": "Historique des points",
            "Leaderboard": "Classement",
            "Trusted Destination Ranking": "Classement fiable des destinations",
            "Open": "Ouvert",
            "Closed": "Fermé",
            "Sign In": "Connexion",
            "Logout": "Déconnexion"
            , "Pay by Card": "Payer par carte"
            , "Payment Method": "Méthode de paiement"
            , "Cash / Manual payment": "Espèces / paiement manuel"
            , "Card payment through Stripe Checkout": "Paiement par carte via Stripe Checkout"
            , "If you choose card, submit the booking first, then pay securely from the booking details page.": "Si vous choisissez la carte, envoyez d'abord la réservation puis payez depuis la page de détails."
            , "Card payment completed successfully.": "Paiement par carte réussi."
            , "Captain": "Chauffeur"
            , "Created": "Créé"
            , "Deposit": "Acompte"
            , "Platform Commission": "Commission plateforme"
            , "Refund Status": "Statut du remboursement"
            , "Cancellation Policy": "Politique d'annulation"
            , "Delete": "Supprimer"
            , "Details": "Détails"
            , "Book": "Réserver"
            , "Edit": "Modifier"
            , "Safe & Verified": "Sûr et vérifié"
            , "Hidden Spots": "Lieux cachés"
            , "Door to Door": "Porte à porte"
            , "Meet Our Captains": "Rencontrez nos chauffeurs"
            , "Trusted local drivers and guides across Jordan.": "Chauffeurs et guides locaux de confiance en Jordanie."
            , "Starting Trip Price (JOD)": "Prix de départ du voyage (JOD)"
            , "Starting Trip Price": "Prix de départ du voyage"
            , "From": "À partir de"
            , "JOD / trip": "JOD / trajet"
            , "Upload image from your computer": "Télécharger une image depuis votre ordinateur"
        }
    };

    const map = dictionary[lang];
    if (!map) return;

    function translateTextNode(node) {
        const original = node.nodeValue.trim();
        if (!original || !map[original]) return;
        node.nodeValue = node.nodeValue.replace(original, map[original]);
    }

    function walk(node) {
        if (node.nodeType === Node.TEXT_NODE) {
            translateTextNode(node);
            return;
        }

        if (node.nodeType !== Node.ELEMENT_NODE) return;
        if (["SCRIPT", "STYLE"].includes(node.tagName)) return;

        for (const child of node.childNodes) walk(child);

        if (node.placeholder && map[node.placeholder]) node.placeholder = map[node.placeholder];
        if (node.title && map[node.title]) node.title = map[node.title];
        if (node.alt && map[node.alt]) node.alt = map[node.alt];
        if (node.value && map[node.value] && ["button", "submit"].includes((node.type || "").toLowerCase())) {
            node.value = map[node.value];
        }
    }

    document.addEventListener("DOMContentLoaded", function () {
        walk(document.body);
        const observer = new MutationObserver(function (mutations) {
            for (const mutation of mutations) {
                for (const node of mutation.addedNodes) {
                    walk(node);
                }
            }
        });
        observer.observe(document.body, { childList: true, subtree: true });
    });
})();