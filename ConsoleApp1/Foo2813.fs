namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2813 = Foo of Foo2812 | Bar

[<RequireQualifiedAccess>]
module Foo2813 =
    let foo: Foo2813 = Foo2813.Foo Foo2812.foo
