namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo947 = Foo of Foo946 | Bar

[<RequireQualifiedAccess>]
module Foo947 =
    let foo: Foo947 = Foo947.Foo Foo946.foo
