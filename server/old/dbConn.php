<?php

$serverName = "103.171.45.118,23896";
/*$serverName = "103.171.45.233,10433";*/
$connectionInfo = array(
    "Database" => "Saneclm_TwentyFive",
    "LoginTimeout" => 30,
    "UID" => "PFPLANW25",
    "PWD" => "M@$@!r*y9qIpMKRKl!*9@2TYH^89"
);

/* Connect using Windows Authentication. */
$conn = sqlsrv_connect($serverName, $connectionInfo);
if ($conn === false) {
    echo "Unable to connect.</br>";
    die(print_r(sqlsrv_errors(), true));
}
?>


