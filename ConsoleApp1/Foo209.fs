namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo209 =
    | Foo of Foo208
    | Bar

[<RequireQualifiedAccess>]
module Foo209 =
    let foo: Foo209 = Foo209.Foo Foo208.foo

    let tryGetFoo (foo: Foo209) : Foo208 option =
        match foo with
        | Foo209.Foo foo -> Some foo
        | Foo209.Bar -> None
