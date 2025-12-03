namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2663 = Foo of Foo2662 | Bar

[<RequireQualifiedAccess>]
module Foo2663 =
    let foo: Foo2663 = Foo2663.Foo Foo2662.foo
