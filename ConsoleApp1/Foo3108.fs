namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3108 =
    | Foo of Foo3107
    | Bar

[<RequireQualifiedAccess>]
module Foo3108 =
    let foo: Foo3108 = Foo3108.Foo Foo3107.foo

    let tryGetFoo (foo: Foo3108) : Foo3107 option =
        match foo with
        | Foo3108.Foo foo -> Some foo
        | Foo3108.Bar -> None
