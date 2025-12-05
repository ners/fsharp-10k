namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5583 =
    | Foo of Foo5582
    | Bar

[<RequireQualifiedAccess>]
module Foo5583 =
    let foo: Foo5583 = Foo5583.Foo Foo5582.foo

    let tryGetFoo (foo: Foo5583) : Foo5582 option =
        match foo with
        | Foo5583.Foo foo -> Some foo
        | Foo5583.Bar -> None
