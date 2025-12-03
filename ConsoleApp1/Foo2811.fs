namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2811 = Foo of Foo2810 | Bar

[<RequireQualifiedAccess>]
module Foo2811 =
    let foo: Foo2811 = Foo2811.Foo Foo2810.foo
