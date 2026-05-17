$(document).ready(function () {

    $('.js-delete').on('click', function (e) {

        e.preventDefault();

        var btn = $(this);

        Swal.fire({
            title: 'Are you sure?',
            text: "This product will be deleted permanently!",
            icon: 'warning',
            showCancelButton: true,
            confirmButtonColor: '#dc3545',
            cancelButtonColor: '#6c757d',
            confirmButtonText: 'Yes, delete it!',
            cancelButtonText: 'Cancel',
            reverseButtons: true

        }).then((result) => {

            if (result.isConfirmed) {

                $.ajax({

                    url: `/Stores/Delete/${btn.data('id')}`,
                    method: 'DELETE',

                    success: function () {

                        btn.parents('tr').fadeOut();

                        Swal.fire(
                            'Deleted!',
                            'Product has been deleted.',
                            'success'
                        );
                    },

                    error: function () {

                        Swal.fire(
                            'Ooops...',
                            'Something went wrong.',
                            'error'
                        );
                    }

                });

            }
            else if (result.dismiss === Swal.DismissReason.cancel) {

                Swal.fire(
                    'Cancelled',
                    'Your product is safe :)',
                    'info'
                );
            }

        });

    });

});