// =====================================================
// MiniBlog - JavaScript (DOM), jQuery ve AJAX işlemleri
// =====================================================

$(function () {

    // CSRF koruması için sayfadaki antiforgery token'ı (form tag helper'ları otomatik ekler)
    function getAntiForgeryToken() {
        return $('input[name="__RequestVerificationToken"]').first().val();
    }

    // -------------------------------------------------
    // 1) CANLI ARAMA (AJAX GET)
    // Kullanıcı yazdıkça, 300 ms bekleyip sunucudan sadece yazı listesini ister
    // ve sayfa yenilenmeden #post-list alanını günceller.
    // -------------------------------------------------
    let searchTimer = null;

    $('#search-input').on('input', function () {
        const query = $(this).val();
        const categoryId = $(this).data('category-id') || '';

        clearTimeout(searchTimer);
        searchTimer = setTimeout(function () {
            $('#search-spinner').removeClass('d-none');

            $.get('/Home/Search', { q: query, categoryId: categoryId })
                .done(function (html) {
                    $('#post-list').html(html);
                })
                .fail(function () {
                    $('#post-list').html('<div class="alert alert-danger">Arama sırasında bir hata oluştu.</div>');
                })
                .always(function () {
                    $('#search-spinner').addClass('d-none');
                });
        }, 300);
    });

    // -------------------------------------------------
    // 2) YORUM EKLEME (AJAX POST)
    // Form normal şekilde gönderilmez; jQuery ile arka planda gönderilir.
    // Sunucu yeni yorumun HTML'ini döner, biz de listenin en üstüne ekleriz.
    // -------------------------------------------------

    // DOM: yorum yazarken karakter sayacını güncelle
    $('#comment-content').on('input', function () {
        $('#char-count').text($(this).val().length);
    });

    $('#comment-form').on('submit', function (e) {
        e.preventDefault(); // sayfanın yenilenmesini engelle

        const $form = $(this);
        const $error = $('#comment-error');
        const content = $.trim($('#comment-content').val());

        $error.text('');
        if (content.length === 0) {
            $error.text('Yorum boş olamaz.');
            return;
        }

        const $button = $form.find('button[type="submit"]').prop('disabled', true);

        $.ajax({
            url: $form.attr('action'),
            type: 'POST',
            data: $form.serialize() // postId, content ve antiforgery token birlikte gider
        })
            .done(function (html) {
                const $comment = $($.parseHTML($.trim(html))).filter('.comment');
                $comment.hide();
                $('#comments').prepend($comment);
                $comment.fadeIn(400);

                $('#comment-content').val('');
                $('#char-count').text('0');
                $('#no-comments').hide();
                changeCommentCount(+1);
            })
            .fail(function (xhr) {
                if (xhr.status === 401) {
                    // Oturum düşmüşse giriş sayfasına yönlendir
                    window.location.href = '/Account/Login?returnUrl=' + encodeURIComponent(window.location.pathname);
                    return;
                }
                $error.text(xhr.status === 400 && xhr.responseText ? xhr.responseText : 'Yorum eklenemedi.');
            })
            .always(function () {
                $button.prop('disabled', false);
            });
    });

    // -------------------------------------------------
    // 3) YORUM SİLME (AJAX POST)
    // Sonradan eklenen yorumlar için de çalışsın diye olay #comments üzerinden dinlenir.
    // -------------------------------------------------
    $('#comments').on('click', '.js-delete-comment', function () {
        if (!confirm('Bu yorumu silmek istediğinize emin misiniz?')) {
            return;
        }

        const id = $(this).data('id');

        $.ajax({
            url: '/Comments/Delete/' + id,
            type: 'POST',
            headers: { 'RequestVerificationToken': getAntiForgeryToken() }
        })
            .done(function () {
                $('#comment-' + id).fadeOut(300, function () {
                    $(this).remove();
                    if ($('#comments .comment').length === 0) {
                        $('#no-comments').show();
                    }
                });
                changeCommentCount(-1);
            })
            .fail(function (xhr) {
                alert(xhr.status === 403 ? 'Bu yorumu silme yetkiniz yok.' : 'Yorum silinemedi.');
            });
    });

    // DOM: başlıktaki yorum sayısını artır / azalt
    function changeCommentCount(delta) {
        const $count = $('#comment-count');
        $count.text(parseInt($count.text(), 10) + delta);
    }

    // DOM: başarı mesajları birkaç saniye sonra kaybolsun
    setTimeout(function () {
        $('.alert-autohide').fadeOut(500);
    }, 4000);
});
