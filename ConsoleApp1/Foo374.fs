namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo374 =
    | Foo of Foo373
    | Bar

[<RequireQualifiedAccess>]
module Foo374 =
    let foo: Foo374 = Foo374.Foo Foo373.foo

    let tryGetFoo (foo: Foo374) : Foo373 option =
        match foo with
        | Foo374.Foo foo -> Some foo
        | Foo374.Bar -> None
