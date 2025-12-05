namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5735 =
    | Foo of Foo5734
    | Bar

[<RequireQualifiedAccess>]
module Foo5735 =
    let foo: Foo5735 = Foo5735.Foo Foo5734.foo

    let tryGetFoo (foo: Foo5735) : Foo5734 option =
        match foo with
        | Foo5735.Foo foo -> Some foo
        | Foo5735.Bar -> None
