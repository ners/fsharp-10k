namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4597 =
    | Foo of Foo4596
    | Bar

[<RequireQualifiedAccess>]
module Foo4597 =
    let foo: Foo4597 = Foo4597.Foo Foo4596.foo

    let tryGetFoo (foo: Foo4597) : Foo4596 option =
        match foo with
        | Foo4597.Foo foo -> Some foo
        | Foo4597.Bar -> None
