namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4489 =
    | Foo of Foo4488
    | Bar

[<RequireQualifiedAccess>]
module Foo4489 =
    let foo: Foo4489 = Foo4489.Foo Foo4488.foo

    let tryGetFoo (foo: Foo4489) : Foo4488 option =
        match foo with
        | Foo4489.Foo foo -> Some foo
        | Foo4489.Bar -> None
