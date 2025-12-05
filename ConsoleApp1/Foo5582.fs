namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5582 =
    | Foo of Foo5581
    | Bar

[<RequireQualifiedAccess>]
module Foo5582 =
    let foo: Foo5582 = Foo5582.Foo Foo5581.foo

    let tryGetFoo (foo: Foo5582) : Foo5581 option =
        match foo with
        | Foo5582.Foo foo -> Some foo
        | Foo5582.Bar -> None
