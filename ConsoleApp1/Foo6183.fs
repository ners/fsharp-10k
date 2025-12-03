namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6183 = Foo of Foo6182 | Bar

[<RequireQualifiedAccess>]
module Foo6183 =
    let foo: Foo6183 = Foo6183.Foo Foo6182.foo
