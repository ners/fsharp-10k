namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5678 =
    | Foo of Foo5677
    | Bar

[<RequireQualifiedAccess>]
module Foo5678 =
    let foo: Foo5678 = Foo5678.Foo Foo5677.foo

    let tryGetFoo (foo: Foo5678) : Foo5677 option =
        match foo with
        | Foo5678.Foo foo -> Some foo
        | Foo5678.Bar -> None
