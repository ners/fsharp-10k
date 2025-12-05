namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5847 =
    | Foo of Foo5846
    | Bar

[<RequireQualifiedAccess>]
module Foo5847 =
    let foo: Foo5847 = Foo5847.Foo Foo5846.foo

    let tryGetFoo (foo: Foo5847) : Foo5846 option =
        match foo with
        | Foo5847.Foo foo -> Some foo
        | Foo5847.Bar -> None
