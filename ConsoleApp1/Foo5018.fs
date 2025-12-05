namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5018 =
    | Foo of Foo5017
    | Bar

[<RequireQualifiedAccess>]
module Foo5018 =
    let foo: Foo5018 = Foo5018.Foo Foo5017.foo

    let tryGetFoo (foo: Foo5018) : Foo5017 option =
        match foo with
        | Foo5018.Foo foo -> Some foo
        | Foo5018.Bar -> None
