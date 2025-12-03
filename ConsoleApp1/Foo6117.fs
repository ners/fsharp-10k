namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6117 = Foo of Foo6116 | Bar

[<RequireQualifiedAccess>]
module Foo6117 =
    let foo: Foo6117 = Foo6117.Foo Foo6116.foo
