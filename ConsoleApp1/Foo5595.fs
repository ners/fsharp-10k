namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5595 =
    | Foo of Foo5594
    | Bar

[<RequireQualifiedAccess>]
module Foo5595 =
    let foo: Foo5595 = Foo5595.Foo Foo5594.foo

    let tryGetFoo (foo: Foo5595) : Foo5594 option =
        match foo with
        | Foo5595.Foo foo -> Some foo
        | Foo5595.Bar -> None
