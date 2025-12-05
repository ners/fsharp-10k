namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5599 =
    | Foo of Foo5598
    | Bar

[<RequireQualifiedAccess>]
module Foo5599 =
    let foo: Foo5599 = Foo5599.Foo Foo5598.foo

    let tryGetFoo (foo: Foo5599) : Foo5598 option =
        match foo with
        | Foo5599.Foo foo -> Some foo
        | Foo5599.Bar -> None
