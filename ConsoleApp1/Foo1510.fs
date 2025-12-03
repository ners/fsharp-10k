namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1510 = Foo of Foo1509 | Bar

[<RequireQualifiedAccess>]
module Foo1510 =
    let foo: Foo1510 = Foo1510.Foo Foo1509.foo
