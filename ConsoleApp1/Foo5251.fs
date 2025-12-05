namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5251 =
    | Foo of Foo5250
    | Bar

[<RequireQualifiedAccess>]
module Foo5251 =
    let foo: Foo5251 = Foo5251.Foo Foo5250.foo

    let tryGetFoo (foo: Foo5251) : Foo5250 option =
        match foo with
        | Foo5251.Foo foo -> Some foo
        | Foo5251.Bar -> None
