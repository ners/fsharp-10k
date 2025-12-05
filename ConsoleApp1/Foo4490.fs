namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4490 =
    | Foo of Foo4489
    | Bar

[<RequireQualifiedAccess>]
module Foo4490 =
    let foo: Foo4490 = Foo4490.Foo Foo4489.foo

    let tryGetFoo (foo: Foo4490) : Foo4489 option =
        match foo with
        | Foo4490.Foo foo -> Some foo
        | Foo4490.Bar -> None
