namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3205 =
    | Foo of Foo3204
    | Bar

[<RequireQualifiedAccess>]
module Foo3205 =
    let foo: Foo3205 = Foo3205.Foo Foo3204.foo

    let tryGetFoo (foo: Foo3205) : Foo3204 option =
        match foo with
        | Foo3205.Foo foo -> Some foo
        | Foo3205.Bar -> None
