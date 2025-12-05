namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3021 =
    | Foo of Foo3020
    | Bar

[<RequireQualifiedAccess>]
module Foo3021 =
    let foo: Foo3021 = Foo3021.Foo Foo3020.foo

    let tryGetFoo (foo: Foo3021) : Foo3020 option =
        match foo with
        | Foo3021.Foo foo -> Some foo
        | Foo3021.Bar -> None
