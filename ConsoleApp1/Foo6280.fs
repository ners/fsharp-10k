namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6280 = Foo of Foo6279 | Bar

[<RequireQualifiedAccess>]
module Foo6280 =
    let foo: Foo6280 = Foo6280.Foo Foo6279.foo
