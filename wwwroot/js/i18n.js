(function () {
    const lang = (document.documentElement.getAttribute("lang") || "en").toLowerCase();
    if (lang === "en") return;

    // [English, Khmer (km), Chinese (zh), French (fr)]
    const entries = [
        // Page Titles & Navigation
        ["Sales & POS", "ការលក់ និង POS", "销售与收银", "Ventes & POS"],
        ["Kitchen & Floor", "ផ្ទះបាយ និងតុអាហារ", "厨房与楼面", "Cuisine & Salle"],
        ["Menu & Inventory", "ម៉ឺនុយ និងស្តុក", "菜单与库存", "Menu & Stock"],
        ["Analytics", "របាយការណ៍", "数据分析", "Analyses"],
        ["Administration", "រដ្ឋបាល និងការកំណត់", "系统管理", "Administration"],
        ["Dashboard", "ផ្ទាំងគ្រប់គ្រង", "仪表板", "Tableau de bord"],
        ["POS / New Order", "POS / កម្មង់ថ្មី", "收银台 / 新订单", "POS / Commande"],
        ["Orders", "ការកម្មង់", "订单", "Commandes"],
        ["Delete / Cancel Order", "លុប / បោះបង់ការកម្មង់", "删除 / 取消订单", "Supprimer / Annuler commande"],
        ["Kitchen Queue", "ជួរផ្ទះបាយ", "厨房队列", "File Cuisine"],
        ["Food Kitchen", "ផ្ទះបាយម្ហូប", "热食厨房", "Cuisine Plats"],
        ["Drink Prep", "រៀបចំភេសជ្ជៈ", "饮品备餐", "Prépa Boissons"],
        ["Food Kitchen Queue", "ជួរផ្ទះបាយម្ហូប", "热食厨房队列", "File Cuisine Plats"],
        ["Drink Prep Queue", "ជួររៀបចំភេសជ្ជៈ", "饮品备餐队列", "File Prépa Boissons"],
        ["Tables", "តុអាហារ", "餐桌", "Tables"],
        ["Table Management", "គ្រប់គ្រងតុ", "餐桌管理", "Gestion Tables"],
        ["Menu", "ម៉ឺនុយ", "菜单", "Menu"],
        ["Menu Items", "មុខម្ហូប", "菜品", "Plats"],
        ["Categories", "ប្រភេទម្ហូប", "分类", "Catégories"],
        ["Inventory", "ស្តុកទំនិញ", "库存", "Inventaire"],
        ["Stock History", "ប្រវត្តិស្តុក", "库存记录", "Historique Stock"],
        ["Reports", "របាយការណ៍", "报表", "Rapports"],
        ["Sales Reports", "របាយការណ៍លក់", "销售报表", "Rapports des ventes"],
        ["Settings", "ការកំណត់", "系统设置", "Paramètres"],
        ["System Interface", "រូបរាងប្រព័ន្ធ", "界面设置", "Interface"],
        ["System Calculation", "ការគណនា និងប្រូម៉ូសិន", "计算与促销", "Calculs & Promos"],
        ["Users & Roles", "អ្នកប្រើប្រាស់ និងតួនាទី", "用户与权限", "Utilisateurs & Rôles"],
        ["System Log", "កំណត់ត្រាប្រព័ន្ធ", "系统日志", "Journal système"],
        ["Clear Logs", "សម្អាតកំណត់ត្រា", "清空日志", "Effacer les journaux"],
        ["Time", "ពេលវេលា", "时间", "Heure"],
        ["User", "អ្នកប្រើប្រាស់", "用户", "Utilisateur"],
        ["Module", "ផ្នែក", "模块", "Module"],
        ["Details", "ព័ត៌មានលម្អិត", "详情", "Détails"],
        ["Logout", "ចាកចេញ", "退出登录", "Déconnexion"],
        ["Staff Accounts", "គណនីបុគ្គលិក", "员工账号", "Comptes du personnel"],
        ["Roles & Permissions", "តួនាទី និងសិទ្ធិប្រើប្រាស់", "角色与权限", "Rôles et permissions"],
        ["+ Add User", "+ បន្ថែមអ្នកប្រើ", "+ 添加用户", "+ Ajouter utilisateur"],
        ["+ Add Role", "+ បន្ថែមតួនាទី", "+ 添加角色", "+ Ajouter rôle"],
        ["Save Permissions", "រក្សាទុកសិទ្ធិ", "保存权限", "Enregistrer permissions"],

        // Dashboard
        ["Total Revenue", "ចំណូលសរុប", "总营收", "Revenu total"],
        ["Active Orders", "កម្មង់កំពុងដំណើរការ", "进行中订单", "Commandes actives"],
        ["Menu Items", "មុខម្ហូប", "菜品总数", "Articles du menu"],
        ["Today's Orders", "ការកម្មង់ថ្ងៃនេះ", "今日订单", "Commandes du jour"],
        ["Last 7 Days Revenue", "ចំណូល ៧ ថ្ងៃចុងក្រោយ", "近7天营收", "Revenus des 7 derniers jours"],
        ["Excludes canceled orders", "មិនរាប់ការកម្មង់ដែលបានបោះបង់", "不含已取消订单", "Hors commandes annulées"],
        ["Order Status Breakdown", "ស្ថានភាពការកម្មង់", "订单状态分布", "Répartition des statuts"],
        ["Recent Orders", "ការកម្មង់ថ្មីៗ", "最近订单", "Commandes récentes"],
        ["View all →", "មើលទាំងអស់ →", "查看全部 →", "Voir tout →"],
        ["No orders yet.", "មិនទាន់មានការកម្មង់ទេ។", "暂无订单。", "Aucune commande."],

        // Common Actions & Labels
        ["All", "ទាំងអស់", "全部", "Tout"],
        ["Search", "ស្វែងរក", "搜索", "Rechercher"],
        ["Filter", "ត្រង", "筛选", "Filtrer"],
        ["Apply", "អនុវត្ត", "应用", "Appliquer"],
        ["Reset", "កំណត់ឡើងវិញ", "重置", "Réinitialiser"],
        ["Clear", "សម្អាត", "清除", "Effacer"],
        ["Cancel", "បោះបង់", "取消", "Annuler"],
        ["Close", "បិទ", "关闭", "Fermer"],
        ["Save", "រក្សាទុក", "保存", "Enregistrer"],
        ["Save Changes", "រក្សាទុកការផ្លាស់ប្តូរ", "保存更改", "Enregistrer"],
        ["Edit", "កែសម្រួល", "编辑", "Modifier"],
        ["Delete", "លុប", "删除", "Supprimer"],
        ["Detail", "លម្អិត", "详情", "Détails"],
        ["Receipt", "វិក្កយបត្រ", "小票", "Reçu"],
        ["Print Receipt", "បោះពុម្ពវិក្កយបត្រ", "打印小票", "Imprimer le reçu"],
        ["Back", "ត្រឡប់ក្រោយ", "返回", "Retour"],
        ["Back to Order", "ត្រឡប់ទៅការកម្មង់", "返回订单", "Retour aux commandes"],
        ["Back to Detail", "ត្រឡប់ទៅលម្អិត", "返回详情", "Retour aux détails"],
        ["Back to Inventory", "ត្រឡប់ទៅស្តុក", "返回库存", "Retour à l'inventaire"],
        ["Actions", "សកម្មភាព", "操作", "Actions"],
        ["Action", "សកម្មភាព", "操作", "Action"],
        ["Status", "ស្ថានភាព", "状态", "Statut"],
        ["Previous", "មុន", "上一页", "Précédent"],
        ["Next", "បន្ទាប់", "下一页", "Suivant"],

        // Statuses & Types
        ["Pending", "រង់ចាំ", "待处理", "En attente"],
        ["Preparing", "កំពុងរៀបចំ", "制作中", "En préparation"],
        ["Ready", "រួចរាល់", "已完成", "Prêt"],
        ["Served", "បានបម្រើ", "已上餐", "Servi"],
        ["Canceled", "បានបោះបង់", "已取消", "Annulé"],
        ["Paid", "បានបង់ប្រាក់", "已支付", "Payé"],
        ["Dine-In", "ញ៉ាំនៅហាង", "堂食", "Sur place"],
        ["DineIn", "ញ៉ាំនៅហាង", "堂食", "Sur place"],
        ["Takeaway", "ខ្ចប់ទៅផ្ទះ", "外带", "À emporter"],
        ["All Types", "គ្រប់ប្រភេទ", "全部类型", "Tous les types"],
        ["All Payments", "គ្រប់ការបង់ប្រាក់", "全部支付方式", "Tous les paiements"],
        ["All Categories", "គ្រប់ប្រភេទម្ហូប", "全部分类", "Toutes les catégories"],
        ["All Zones", "គ្រប់តំបន់", "全部区域", "Toutes les zones"],
        ["All Statuses", "គ្រប់ស្ថានភាព", "全部状态", "Tous les statuts"],

        // POS & Orders
        ["Filter dishes...", "ស្វែងរកមុខម្ហូប...", "搜索菜品...", "Filtrer les plats..."],
        ["Order Type", "ប្រភេទកម្មង់", "订单类型", "Type de commande"],
        ["Click any dish on the left to add it to this ticket.", "ចុចលើម្ហូបនៅខាងឆ្វេងដើម្បីបន្ថែម។", "点击左侧菜品添加到订单。", "Cliquez sur un plat à gauche pour l'ajouter."],
        ["Subtotal", "សរុបរង", "小计", "Sous-total"],
        ["Discount", "បញ្ចុះតម្លៃ", "折扣", "Remise"],
        ["Discounts", "បញ្ចុះតម្លៃ", "优惠折扣", "Promotions"],
        ["+ Add Combo", "+ បន្ថែមឈុត", "+ 添加套餐", "+ Ajouter combo"],
        ["Active Deals & Combos", "ប្រូម៉ូសិន និងឈុតបញ្ចុះតម្លៃ", "当前优惠与套餐", "Offres et combos actifs"],
        ["Grand Total", "សរុបរួម", "总计", "Total général"],
        ["TOTAL", "សរុប", "合计", "TOTAL"],
        ["Pay & Place Order", "បង់ប្រាក់ និងបញ្ជាក់", "支付并下单", "Payer et commander"],
        ["Amount Due", "ទឹកប្រាក់ត្រូវបង់", "应付金额", "Montant dû"],
        ["Select Payment Method", "ជ្រើសរើសវិធីបង់ប្រាក់", "选择支付方式", "Mode de paiement"],
        ["Cash", "សាច់ប្រាក់", "现金", "Espèces"],
        ["Cash Received ($)", "ប្រាក់ទទួល ($)", "实收现金 ($)", "Espèces reçues ($)"],
        ["Cash Received", "ប្រាក់ទទួល", "实收现金", "Espèces reçues"],
        ["Change", "ប្រាក់អាប់", "找零", "Monnaie"],
        ["Exact", "គ្រប់ចំនួន", "刚好", "Exact"],
        ["Confirm Payment", "បញ្ជាក់ការបង់ប្រាក់", "确认支付", "Confirmer le paiement"],
        ["Scan KHQR to Pay", "ស្កេន KHQR ដើម្បីបង់ប្រាក់", "扫描 KHQR 支付", "Scanner KHQR pour payer"],
        ["Order", "ការកម្មង់", "订单", "Commande"],
        ["Customer", "អតិថិជន", "顾客", "Client"],
        ["Service", "សេវាកម្ម", "服务类型", "Service"],
        ["Items", "មុខម្ហូប", "数量", "Articles"],
        ["Total", "សរុប", "总计", "Total"],
        ["Payment Method", "វិធីបង់ប្រាក់", "支付方式", "Mode de paiement"],
        ["Dish", "មុខម្ហូប", "菜品", "Plat"],
        ["Qty", "ចំនួន", "数量", "Qté"],
        ["Unit Price", "តម្លៃឯកតា", "单价", "Prix unitaire"],
        ["Newest First", "ថ្មីជាងគេមុន", "最新优先", "Plus récents"],
        ["Oldest First", "ចាស់ជាងគេមុន", "最早优先", "Plus anciens"],
        ["Total: High to Low", "សរុប៖ ខ្ពស់ទៅទាប", "金额：从高到低", "Total : décroissant"],
        ["Total: Low to High", "សរុប៖ ទាបទៅខ្ពស់", "金额：从低到高", "Total : croissant"],
        ["No orders match the current filter.", "គ្មានការកម្មង់ត្រូវនឹងការស្វែងរកទេ។", "没有符合条件的订单。", "Aucune commande correspondante."],
        ["Cancel & Refund Order", "បោះបង់ និងសងប្រាក់វិញ", "取消并退款", "Annuler et rembourser"],
        ["Confirm Cancel & Refund", "បញ្ជាក់ការបោះបង់ និងសងប្រាក់", "确认取消并退款", "Confirmer l'annulation"],
        ["Canceled / Refund Note", "កំណត់ត្រាបោះបង់ / សងប្រាក់", "取消/退款备注", "Note d'annulation"],

        // Kitchen Queue
        ["Start Cooking", "ចាប់ផ្តើមចម្អិន", "开始烹饪", "Commencer"],
        ["Start Preparing", "ចាប់ផ្តើមរៀបចំ", "开始制作", "Commencer"],
        ["Mark Ready", "សម្គាល់ថារួចរាល់", "标记已完成", "Marquer prêt"],
        ["Complete", "បញ្ចប់", "完成出餐", "Terminer"],
        ["Call", "ហៅលេខ", "叫号", "Appeler"],
        ["No pending tickets.", "គ្មានសំបុត្ររង់ចាំទេ។", "暂无待处理订单。", "Aucun ticket en attente."],

        // Tables
        ["Available", "ទំនេរ", "空闲", "Disponible"],
        ["Occupied", "មានភ្ញៀវ", "占用中", "Occupée"],
        ["Reserved", "បានកក់", "已预订", "Réservée"],
        ["Mark Occupied", "ដាក់ថាមានភ្ញៀវ", "设为占用", "Marquer occupée"],
        ["Mark Available", "ដាក់ថាទំនេរ", "设为空闲", "Marquer disponible"],
        ["Release", "ដោះលែង", "释放", "Libérer"],
        ["Zone", "តំបន់", "区域", "Zone"],
        ["Seats", "កៅអី", "座位数", "Places"],
        ["Sort By", "តម្រៀបតាម", "排序方式", "Trier par"],

        // Menu, Categories & Inventory
        ["Add Category", "បន្ថែមប្រភេទ", "添加分类", "Ajouter catégorie"],
        ["Add Menu Item", "បន្ថែមមុខម្ហូប", "添加菜品", "Ajouter plat"],
        ["Recipe", "រូបមន្ត", "配方", "Recette"],
        ["In Stock", "មានស្តុក", "库存充足", "En stock"],
        ["Low Stock", "ស្តុកទាប", "库存偏低", "Stock faible"],
        ["Out of Stock", "អស់ស្តុក", "缺货", "Rupture"],
        ["Restock", "បញ្ចូលស្តុក", "补货", "Réapprovisionner"],
        ["Waste", "ខូចខាត", "损耗", "Perte"],

        // Reports
        ["Today", "ថ្ងៃនេះ", "今天", "Aujourd'hui"],
        ["Last 7 Days", "៧ ថ្ងៃចុងក្រោយ", "最近7天", "7 derniers jours"],
        ["This Month", "ខែនេះ", "本月", "Ce mois-ci"],
        ["Custom Range", "កំណត់កាលបរិច្ឆេទ", "自定义范围", "Période personnalisée"],
        ["From", "ចាប់ពី", "从", "Du"],
        ["To", "ដល់", "至", "Au"],
        ["Category", "ប្រភេទ", "分类", "Catégorie"],
        ["Payment", "ការបង់ប្រាក់", "支付", "Paiement"],
        ["Gross Revenue", "ចំណូលដុល", "总营业额", "Revenu brut"],
        ["Total Orders", "ការកម្មង់សរុប", "订单总数", "Total commandes"],
        ["Average Order Value", "តម្លៃមធ្យមក្នុងមួយវិក្កយបត្រ", "客单价", "Panier moyen"],
        ["Tax & Service", "ពន្ធ និងសេវាកម្ម", "税费与服务费", "Taxes & Service"],
        ["Payment Breakdown", "សង្ខេបការបង់ប្រាក់", "支付明细", "Détail des paiements"],
        ["Total Cash Change Given", "ប្រាក់អាប់សរុប", "找零总额", "Monnaie rendue"],
        ["Canceled & Refunded Orders", "ការកម្មង់ដែលបានបោះបង់ និងសងប្រាក់", "取消与退款订单", "Commandes annulées"],
        ["Top-Selling Menu Items", "មុខម្ហូបលក់ដាច់បំផុត", "热销菜品", "Plats les plus vendus"],
        ["Category Revenue Breakdown", "ចំណូលតាមប្រភេទម្ហូប", "分类营收占比", "Revenus par catégorie"],
        ["Qty Sold", "ចំនួនលក់", "销量", "Qté vendue"],
        ["Revenue", "ចំណូល", "营收", "Revenu"],
        ["Share", "ភាគរយ", "占比", "Part"],

        // Settings
        ["Brand Identity", "អត្តសញ្ញាណហាង", "品牌信息", "Identité de marque"],
        ["Restaurant Name", "ឈ្មោះភោជនីយដ្ឋាន", "餐厅名称", "Nom du restaurant"],
        ["Brand Logo", "ឡូហ្គោហាង", "品牌标志", "Logo"],
        ["Remove current logo", "លុបឡូហ្គោបច្ចុប្បន្ន", "移除当前标志", "Supprimer le logo actuel"],
        ["Language & Theme Mode", "ភាសា និងផ្ទៃប្រព័ន្ធ", "语言与主题", "Langue & Thème"],
        ["Interface Language", "ភាសាប្រព័ន្ធ", "界面语言", "Langue de l'interface"],
        ["Theme Mode", "ផ្ទៃប្រព័ន្ធ", "主题模式", "Mode d'affichage"],
        ["Light Mode", "ផ្ទៃភ្លឺ", "浅色模式", "Mode clair"],
        ["Dark Mode", "ផ្ទៃងងឹត", "深色模式", "Mode sombre"],
        ["Primary Accent & Color", "ពណ៌ចម្បង", "主色调", "Couleur principale"],
        ["Preset Swatch", "ពណ៌គំរូ", "预设色板", "Couleur prédéfinie"],
        ["Color Picker", "ជ្រើសរើសពណ៌", "取色器", "Sélecteur de couleur"],
        ["UI Density & Display", "ដង់ស៊ីតេ និងការបង្ហាញ", "界面密度与显示", "Densité & Affichage"],
        ["UI Density", "ដង់ស៊ីតេ UI", "界面密度", "Densité de l'interface"],
        ["Comfortable (Default)", "ធម្មតា (លំនាំដើម)", "舒适（默认）", "Confortable (Défaut)"],
        ["Compact (High Density)", "បង្រួម", "紧凑", "Compact"],
        ["Show dish photos on POS menu grid", "បង្ហាញរូបភាពម្ហូបលើ POS", "在 POS 菜单显示菜品图片", "Afficher les photos sur le POS"],
        ["Season Design", "រចនាតាមរដូវកាល", "节日主题", "Thème saisonnier"],
        ["Active Seasonal Theme", "រដូវកាលកំពុងប្រើ", "当前节日主题", "Thème saisonnier actif"],
        ["Call Voice", "សំឡេងហៅលេខ", "叫号语音", "Voix d'appel"],
        ["Test Voice", "សាកល្បងសំឡេង", "试听语音", "Tester la voix"],
        ["Voice", "សំឡេង", "声音", "Voix"],
        ["Voice Language", "ភាសាសំឡេង", "语音语言", "Langue vocale"],
        ["Woman", "ស្រី", "女声", "Femme"],
        ["Man", "ប្រុស", "男声", "Homme"],
        ["Save Interface Settings", "រក្សាទុកការកំណត់រូបរាង", "保存界面设置", "Enregistrer l'interface"],
        ["Tax, Currency & Order Number Reset", "ពន្ធ រូបិយប័ណ្ណ និងលេខរៀងកម្មង់", "税率、货币与订单重置", "Taxes, Devise & Réinitialisation"],
        ["Currency", "រូបិយប័ណ្ណ", "货币", "Devise"],
        ["Tax (%)", "ពន្ធ (%)", "税率 (%)", "Taxe (%)"],
        ["Service (%)", "សេវាកម្ម (%)", "服务费 (%)", "Service (%)"],
        ["Daily Reset Time", "ម៉ោងកំណត់លេខឡើងវិញ", "每日重置时间", "Heure de réinitialisation"],
        ["Save Calculation Settings", "រក្សាទុកការកំណត់គណនា", "保存计算设置", "Enregistrer les calculs"],
        ["Promotions, Combo Discounts & Free Deals", "ប្រូម៉ូសិន និងការបញ្ចុះតម្លៃ", "促销、套餐折扣与买赠", "Promotions & Offres"],
        ["+ Add Deal", "+ បន្ថែមប្រូម៉ូសិន", "+ 添加优惠", "+ Ajouter une offre"]
    ];

    const colIdx = lang === "km" ? 1 : lang === "zh" ? 2 : lang === "fr" ? 3 : 0;
    if (colIdx === 0) return;

    const map = new Map();
    entries.forEach(row => {
        if (row[0] && row[colIdx]) {
            map.set(row[0], row[colIdx]);
        }
    });

    function translateText(raw) {
        if (!raw) return raw;
        const trimmed = raw.trim();
        if (!trimmed) return raw;
        if (map.has(trimmed)) {
            return raw.replace(trimmed, map.get(trimmed));
        }
        return raw;
    }

    const skipTags = new Set(["SCRIPT", "STYLE", "NOSCRIPT", "CODE", "PRE", "TEXTAREA"]);

    function walkAndTranslate(root) {
        if (!root) return;
        const walker = document.createTreeWalker(root, NodeFilter.SHOW_TEXT, {
            acceptNode(node) {
                const parent = node.parentElement;
                if (!parent || skipTags.has(parent.tagName)) return NodeFilter.FILTER_REJECT;
                if (!node.nodeValue || !node.nodeValue.trim()) return NodeFilter.FILTER_REJECT;
                return NodeFilter.FILTER_ACCEPT;
            }
        });

        const nodes = [];
        while (walker.nextNode()) nodes.push(walker.currentNode);
        nodes.forEach(n => {
            const nextVal = translateText(n.nodeValue);
            if (nextVal !== n.nodeValue) n.nodeValue = nextVal;
        });

        if (root.querySelectorAll) {
            root.querySelectorAll("input[placeholder], textarea[placeholder], option").forEach(el => {
                if (el.tagName === "OPTION") {
                    const t = translateText(el.textContent);
                    if (t !== el.textContent) el.textContent = t;
                } else {
                    const ph = el.getAttribute("placeholder");
                    if (ph && map.has(ph.trim())) {
                        el.setAttribute("placeholder", map.get(ph.trim()));
                    }
                }
            });
        }
    }

    walkAndTranslate(document.body);

    const observer = new MutationObserver(mutations => {
        mutations.forEach(m => {
            m.addedNodes.forEach(node => {
                if (node.nodeType === Node.ELEMENT_NODE) {
                    walkAndTranslate(node);
                } else if (node.nodeType === Node.TEXT_NODE && node.parentElement && !skipTags.has(node.parentElement.tagName)) {
                    const nextVal = translateText(node.nodeValue);
                    if (nextVal !== node.nodeValue) node.nodeValue = nextVal;
                }
            });
        });
    });

    observer.observe(document.body, { childList: true, subtree: true });
})();
