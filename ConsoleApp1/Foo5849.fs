namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5849 =
    | Foo of Foo5848
    | Bar

[<RequireQualifiedAccess>]
module Foo5849 =
    let foo: Foo5849 = Foo5849.Foo Foo5848.foo

    let tryGetFoo (foo: Foo5849) : Foo5848 option =
        match foo with
        | Foo5849.Foo foo -> Some foo
        | Foo5849.Bar -> None
