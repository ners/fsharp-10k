namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8179 =
    | Foo of Foo8178
    | Bar

[<RequireQualifiedAccess>]
module Foo8179 =
    let foo: Foo8179 = Foo8179.Foo Foo8178.foo

    let tryGetFoo (foo: Foo8179) : Foo8178 option =
        match foo with
        | Foo8179.Foo foo -> Some foo
        | Foo8179.Bar -> None
