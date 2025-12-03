namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9947 = Foo of Foo9946 | Bar

[<RequireQualifiedAccess>]
module Foo9947 =
    let foo: Foo9947 = Foo9947.Foo Foo9946.foo
