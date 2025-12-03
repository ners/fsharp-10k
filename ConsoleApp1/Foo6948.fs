namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6948 = Foo of Foo6947 | Bar

[<RequireQualifiedAccess>]
module Foo6948 =
    let foo: Foo6948 = Foo6948.Foo Foo6947.foo
