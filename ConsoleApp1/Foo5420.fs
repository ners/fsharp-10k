namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5420 =
    | Foo of Foo5419
    | Bar

[<RequireQualifiedAccess>]
module Foo5420 =
    let foo: Foo5420 = Foo5420.Foo Foo5419.foo

    let tryGetFoo (foo: Foo5420) : Foo5419 option =
        match foo with
        | Foo5420.Foo foo -> Some foo
        | Foo5420.Bar -> None
