namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5621 =
    | Foo of Foo5620
    | Bar

[<RequireQualifiedAccess>]
module Foo5621 =
    let foo: Foo5621 = Foo5621.Foo Foo5620.foo

    let tryGetFoo (foo: Foo5621) : Foo5620 option =
        match foo with
        | Foo5621.Foo foo -> Some foo
        | Foo5621.Bar -> None
