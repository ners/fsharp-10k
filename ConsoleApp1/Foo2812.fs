namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2812 =
    | Foo of Foo2811
    | Bar

[<RequireQualifiedAccess>]
module Foo2812 =
    let foo: Foo2812 = Foo2812.Foo Foo2811.foo

    let tryGetFoo (foo: Foo2812) : Foo2811 option =
        match foo with
        | Foo2812.Foo foo -> Some foo
        | Foo2812.Bar -> None
