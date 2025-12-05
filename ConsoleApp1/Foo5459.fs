namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5459 =
    | Foo of Foo5458
    | Bar

[<RequireQualifiedAccess>]
module Foo5459 =
    let foo: Foo5459 = Foo5459.Foo Foo5458.foo

    let tryGetFoo (foo: Foo5459) : Foo5458 option =
        match foo with
        | Foo5459.Foo foo -> Some foo
        | Foo5459.Bar -> None
