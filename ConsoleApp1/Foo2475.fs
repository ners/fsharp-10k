namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2475 = Foo of Foo2474 | Bar

[<RequireQualifiedAccess>]
module Foo2475 =
    let foo: Foo2475 = Foo2475.Foo Foo2474.foo
