namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3452 =
    | Foo of Foo3451
    | Bar

[<RequireQualifiedAccess>]
module Foo3452 =
    let foo: Foo3452 = Foo3452.Foo Foo3451.foo

    let tryGetFoo (foo: Foo3452) : Foo3451 option =
        match foo with
        | Foo3452.Foo foo -> Some foo
        | Foo3452.Bar -> None
