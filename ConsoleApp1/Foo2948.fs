namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2948 = Foo of Foo2947 | Bar

[<RequireQualifiedAccess>]
module Foo2948 =
    let foo: Foo2948 = Foo2948.Foo Foo2947.foo
