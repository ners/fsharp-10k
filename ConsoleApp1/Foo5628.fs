namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5628 =
    | Foo of Foo5627
    | Bar

[<RequireQualifiedAccess>]
module Foo5628 =
    let foo: Foo5628 = Foo5628.Foo Foo5627.foo

    let tryGetFoo (foo: Foo5628) : Foo5627 option =
        match foo with
        | Foo5628.Foo foo -> Some foo
        | Foo5628.Bar -> None
