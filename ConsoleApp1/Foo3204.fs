namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3204 =
    | Foo of Foo3203
    | Bar

[<RequireQualifiedAccess>]
module Foo3204 =
    let foo: Foo3204 = Foo3204.Foo Foo3203.foo

    let tryGetFoo (foo: Foo3204) : Foo3203 option =
        match foo with
        | Foo3204.Foo foo -> Some foo
        | Foo3204.Bar -> None
