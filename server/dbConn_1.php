<?php

$serverName = "13.235.212.164, 10433";
/*$serverName = "0.0.0.0, 10433";*/
$connectionInfo = array(
    "Database" => "SANeSFA_TwentyThree",
    "LoginTimeout" => 30,
    "UID" => "sa",
    "PWD" => "rZC*=UCNg9?B8m"
);

/* Connect using Windows Authentication. */
$conn = sqlsrv_connect($serverName, $connectionInfo);
if ($conn === false) {
    echo "Unable to connect.</br>";
    die(print_r(sqlsrv_errors(), true));
}
?>


