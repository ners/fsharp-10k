namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5532 =
    | Foo of Foo5531
    | Bar

[<RequireQualifiedAccess>]
module Foo5532 =
    let foo: Foo5532 = Foo5532.Foo Foo5531.foo

    let tryGetFoo (foo: Foo5532) : Foo5531 option =
        match foo with
        | Foo5532.Foo foo -> Some foo
        | Foo5532.Bar -> None
