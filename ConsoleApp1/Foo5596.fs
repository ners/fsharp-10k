namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5596 =
    | Foo of Foo5595
    | Bar

[<RequireQualifiedAccess>]
module Foo5596 =
    let foo: Foo5596 = Foo5596.Foo Foo5595.foo

    let tryGetFoo (foo: Foo5596) : Foo5595 option =
        match foo with
        | Foo5596.Foo foo -> Some foo
        | Foo5596.Bar -> None
