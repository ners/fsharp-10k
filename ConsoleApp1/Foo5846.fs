namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5846 =
    | Foo of Foo5845
    | Bar

[<RequireQualifiedAccess>]
module Foo5846 =
    let foo: Foo5846 = Foo5846.Foo Foo5845.foo

    let tryGetFoo (foo: Foo5846) : Foo5845 option =
        match foo with
        | Foo5846.Foo foo -> Some foo
        | Foo5846.Bar -> None
