namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6509 = Foo of Foo6508 | Bar

[<RequireQualifiedAccess>]
module Foo6509 =
    let foo: Foo6509 = Foo6509.Foo Foo6508.foo
