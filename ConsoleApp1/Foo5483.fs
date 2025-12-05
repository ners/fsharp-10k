namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5483 =
    | Foo of Foo5482
    | Bar

[<RequireQualifiedAccess>]
module Foo5483 =
    let foo: Foo5483 = Foo5483.Foo Foo5482.foo

    let tryGetFoo (foo: Foo5483) : Foo5482 option =
        match foo with
        | Foo5483.Foo foo -> Some foo
        | Foo5483.Bar -> None
