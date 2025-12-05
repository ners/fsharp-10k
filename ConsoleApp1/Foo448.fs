namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo448 =
    | Foo of Foo447
    | Bar

[<RequireQualifiedAccess>]
module Foo448 =
    let foo: Foo448 = Foo448.Foo Foo447.foo

    let tryGetFoo (foo: Foo448) : Foo447 option =
        match foo with
        | Foo448.Foo foo -> Some foo
        | Foo448.Bar -> None
