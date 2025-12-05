namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5533 =
    | Foo of Foo5532
    | Bar

[<RequireQualifiedAccess>]
module Foo5533 =
    let foo: Foo5533 = Foo5533.Foo Foo5532.foo

    let tryGetFoo (foo: Foo5533) : Foo5532 option =
        match foo with
        | Foo5533.Foo foo -> Some foo
        | Foo5533.Bar -> None
