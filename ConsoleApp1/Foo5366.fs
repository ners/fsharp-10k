namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5366 =
    | Foo of Foo5365
    | Bar

[<RequireQualifiedAccess>]
module Foo5366 =
    let foo: Foo5366 = Foo5366.Foo Foo5365.foo

    let tryGetFoo (foo: Foo5366) : Foo5365 option =
        match foo with
        | Foo5366.Foo foo -> Some foo
        | Foo5366.Bar -> None
