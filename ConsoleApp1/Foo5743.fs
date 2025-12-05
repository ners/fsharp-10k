namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5743 =
    | Foo of Foo5742
    | Bar

[<RequireQualifiedAccess>]
module Foo5743 =
    let foo: Foo5743 = Foo5743.Foo Foo5742.foo

    let tryGetFoo (foo: Foo5743) : Foo5742 option =
        match foo with
        | Foo5743.Foo foo -> Some foo
        | Foo5743.Bar -> None
