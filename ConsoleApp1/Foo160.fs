namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo160 =
    | Foo of Foo159
    | Bar

[<RequireQualifiedAccess>]
module Foo160 =
    let foo: Foo160 = Foo160.Foo Foo159.foo

    let tryGetFoo (foo: Foo160) : Foo159 option =
        match foo with
        | Foo160.Foo foo -> Some foo
        | Foo160.Bar -> None
