namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6864 = Foo of Foo6863 | Bar

[<RequireQualifiedAccess>]
module Foo6864 =
    let foo: Foo6864 = Foo6864.Foo Foo6863.foo
