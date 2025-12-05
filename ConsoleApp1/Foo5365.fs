namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5365 =
    | Foo of Foo5364
    | Bar

[<RequireQualifiedAccess>]
module Foo5365 =
    let foo: Foo5365 = Foo5365.Foo Foo5364.foo

    let tryGetFoo (foo: Foo5365) : Foo5364 option =
        match foo with
        | Foo5365.Foo foo -> Some foo
        | Foo5365.Bar -> None
