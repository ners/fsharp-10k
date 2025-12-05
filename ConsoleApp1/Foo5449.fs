namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5449 =
    | Foo of Foo5448
    | Bar

[<RequireQualifiedAccess>]
module Foo5449 =
    let foo: Foo5449 = Foo5449.Foo Foo5448.foo

    let tryGetFoo (foo: Foo5449) : Foo5448 option =
        match foo with
        | Foo5449.Foo foo -> Some foo
        | Foo5449.Bar -> None
