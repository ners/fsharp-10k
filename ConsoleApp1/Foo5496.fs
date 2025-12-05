namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5496 =
    | Foo of Foo5495
    | Bar

[<RequireQualifiedAccess>]
module Foo5496 =
    let foo: Foo5496 = Foo5496.Foo Foo5495.foo

    let tryGetFoo (foo: Foo5496) : Foo5495 option =
        match foo with
        | Foo5496.Foo foo -> Some foo
        | Foo5496.Bar -> None
