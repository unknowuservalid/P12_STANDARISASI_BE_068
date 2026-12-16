SET search_path TO app_helpdesk;

SELECT * FROM kat_mst_getdata(
    p_keyword => '',
    p_status  => '',
    p_urut    => 'kat_nama asc',
    p_halaman => 1,
    p_limit   => 10
);

 SELECT kat_id, kat_nama, kat_status, kat_created_by, kat_modif_by, kat_modif_date
  FROM app_helpdesk.mst_kategori
   ORDER BY kat_id; 

SELECT kat_id, kat_nama, kat_status, kat_created_by, kat_modif_by, kat_modif_date
FROM app_helpdesk.mst_kategori
ORDER BY kat_id;

SELECT tek_id, tek_nama, tek_email, tek_no_hp, tek_status, tek_created_by, tek_modif_by, tek_modif_date
FROM app_helpdesk.mst_teknisi
ORDER BY tek_id;