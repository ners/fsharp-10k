namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5493 =
    | Foo of Foo5492
    | Bar

[<RequireQualifiedAccess>]
module Foo5493 =
    let foo: Foo5493 = Foo5493.Foo Foo5492.foo

    let tryGetFoo (foo: Foo5493) : Foo5492 option =
        match foo with
        | Foo5493.Foo foo -> Some foo
        | Foo5493.Bar -> None
