namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9509 = Foo of Foo9508 | Bar

[<RequireQualifiedAccess>]
module Foo9509 =
    let foo: Foo9509 = Foo9509.Foo Foo9508.foo
