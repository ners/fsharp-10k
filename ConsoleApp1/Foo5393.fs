namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5393 =
    | Foo of Foo5392
    | Bar

[<RequireQualifiedAccess>]
module Foo5393 =
    let foo: Foo5393 = Foo5393.Foo Foo5392.foo

    let tryGetFoo (foo: Foo5393) : Foo5392 option =
        match foo with
        | Foo5393.Foo foo -> Some foo
        | Foo5393.Bar -> None
