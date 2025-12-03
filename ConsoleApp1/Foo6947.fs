namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6947 = Foo of Foo6946 | Bar

[<RequireQualifiedAccess>]
module Foo6947 =
    let foo: Foo6947 = Foo6947.Foo Foo6946.foo
