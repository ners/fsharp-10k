namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3133 =
    | Foo of Foo3132
    | Bar

[<RequireQualifiedAccess>]
module Foo3133 =
    let foo: Foo3133 = Foo3133.Foo Foo3132.foo

    let tryGetFoo (foo: Foo3133) : Foo3132 option =
        match foo with
        | Foo3133.Foo foo -> Some foo
        | Foo3133.Bar -> None
