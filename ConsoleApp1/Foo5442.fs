namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5442 =
    | Foo of Foo5441
    | Bar

[<RequireQualifiedAccess>]
module Foo5442 =
    let foo: Foo5442 = Foo5442.Foo Foo5441.foo

    let tryGetFoo (foo: Foo5442) : Foo5441 option =
        match foo with
        | Foo5442.Foo foo -> Some foo
        | Foo5442.Bar -> None
