namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2510 = Foo of Foo2509 | Bar

[<RequireQualifiedAccess>]
module Foo2510 =
    let foo: Foo2510 = Foo2510.Foo Foo2509.foo
