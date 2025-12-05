namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo812 =
    | Foo of Foo811
    | Bar

[<RequireQualifiedAccess>]
module Foo812 =
    let foo: Foo812 = Foo812.Foo Foo811.foo

    let tryGetFoo (foo: Foo812) : Foo811 option =
        match foo with
        | Foo812.Foo foo -> Some foo
        | Foo812.Bar -> None
