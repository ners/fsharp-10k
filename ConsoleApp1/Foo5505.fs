namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5505 =
    | Foo of Foo5504
    | Bar

[<RequireQualifiedAccess>]
module Foo5505 =
    let foo: Foo5505 = Foo5505.Foo Foo5504.foo

    let tryGetFoo (foo: Foo5505) : Foo5504 option =
        match foo with
        | Foo5505.Foo foo -> Some foo
        | Foo5505.Bar -> None
