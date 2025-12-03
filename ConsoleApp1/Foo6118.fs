namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6118 = Foo of Foo6117 | Bar

[<RequireQualifiedAccess>]
module Foo6118 =
    let foo: Foo6118 = Foo6118.Foo Foo6117.foo
