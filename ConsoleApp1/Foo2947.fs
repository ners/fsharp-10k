namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2947 = Foo of Foo2946 | Bar

[<RequireQualifiedAccess>]
module Foo2947 =
    let foo: Foo2947 = Foo2947.Foo Foo2946.foo
