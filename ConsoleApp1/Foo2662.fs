namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2662 = Foo of Foo2661 | Bar

[<RequireQualifiedAccess>]
module Foo2662 =
    let foo: Foo2662 = Foo2662.Foo Foo2661.foo
