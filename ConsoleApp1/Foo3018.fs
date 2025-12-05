namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3018 =
    | Foo of Foo3017
    | Bar

[<RequireQualifiedAccess>]
module Foo3018 =
    let foo: Foo3018 = Foo3018.Foo Foo3017.foo

    let tryGetFoo (foo: Foo3018) : Foo3017 option =
        match foo with
        | Foo3018.Foo foo -> Some foo
        | Foo3018.Bar -> None
