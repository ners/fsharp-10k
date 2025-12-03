namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3510 = Foo of Foo3509 | Bar

[<RequireQualifiedAccess>]
module Foo3510 =
    let foo: Foo3510 = Foo3510.Foo Foo3509.foo
