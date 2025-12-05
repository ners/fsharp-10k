namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2811 =
    | Foo of Foo2810
    | Bar

[<RequireQualifiedAccess>]
module Foo2811 =
    let foo: Foo2811 = Foo2811.Foo Foo2810.foo

    let tryGetFoo (foo: Foo2811) : Foo2810 option =
        match foo with
        | Foo2811.Foo foo -> Some foo
        | Foo2811.Bar -> None
