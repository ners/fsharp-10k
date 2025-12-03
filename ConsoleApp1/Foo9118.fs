namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9118 = Foo of Foo9117 | Bar

[<RequireQualifiedAccess>]
module Foo9118 =
    let foo: Foo9118 = Foo9118.Foo Foo9117.foo
