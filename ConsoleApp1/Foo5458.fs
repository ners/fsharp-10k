namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5458 =
    | Foo of Foo5457
    | Bar

[<RequireQualifiedAccess>]
module Foo5458 =
    let foo: Foo5458 = Foo5458.Foo Foo5457.foo

    let tryGetFoo (foo: Foo5458) : Foo5457 option =
        match foo with
        | Foo5458.Foo foo -> Some foo
        | Foo5458.Bar -> None
