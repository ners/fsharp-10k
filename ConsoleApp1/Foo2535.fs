namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2535 = Foo of Foo2534 | Bar

[<RequireQualifiedAccess>]
module Foo2535 =
    let foo: Foo2535 = Foo2535.Foo Foo2534.foo
