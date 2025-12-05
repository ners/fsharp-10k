namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5863 =
    | Foo of Foo5862
    | Bar

[<RequireQualifiedAccess>]
module Foo5863 =
    let foo: Foo5863 = Foo5863.Foo Foo5862.foo

    let tryGetFoo (foo: Foo5863) : Foo5862 option =
        match foo with
        | Foo5863.Foo foo -> Some foo
        | Foo5863.Bar -> None
