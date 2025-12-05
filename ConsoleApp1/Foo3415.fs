namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3415 =
    | Foo of Foo3414
    | Bar

[<RequireQualifiedAccess>]
module Foo3415 =
    let foo: Foo3415 = Foo3415.Foo Foo3414.foo

    let tryGetFoo (foo: Foo3415) : Foo3414 option =
        match foo with
        | Foo3415.Foo foo -> Some foo
        | Foo3415.Bar -> None
