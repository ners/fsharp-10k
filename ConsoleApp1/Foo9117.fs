namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9117 = Foo of Foo9116 | Bar

[<RequireQualifiedAccess>]
module Foo9117 =
    let foo: Foo9117 = Foo9117.Foo Foo9116.foo
