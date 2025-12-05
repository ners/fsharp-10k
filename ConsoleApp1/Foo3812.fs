namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3812 =
    | Foo of Foo3811
    | Bar

[<RequireQualifiedAccess>]
module Foo3812 =
    let foo: Foo3812 = Foo3812.Foo Foo3811.foo

    let tryGetFoo (foo: Foo3812) : Foo3811 option =
        match foo with
        | Foo3812.Foo foo -> Some foo
        | Foo3812.Bar -> None
