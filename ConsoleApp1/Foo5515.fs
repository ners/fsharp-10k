namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5515 =
    | Foo of Foo5514
    | Bar

[<RequireQualifiedAccess>]
module Foo5515 =
    let foo: Foo5515 = Foo5515.Foo Foo5514.foo

    let tryGetFoo (foo: Foo5515) : Foo5514 option =
        match foo with
        | Foo5515.Foo foo -> Some foo
        | Foo5515.Bar -> None
