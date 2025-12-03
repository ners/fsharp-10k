namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2828 = Foo of Foo2827 | Bar

[<RequireQualifiedAccess>]
module Foo2828 =
    let foo: Foo2828 = Foo2828.Foo Foo2827.foo
