namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2534 = Foo of Foo2533 | Bar

[<RequireQualifiedAccess>]
module Foo2534 =
    let foo: Foo2534 = Foo2534.Foo Foo2533.foo
