namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4834 =
    | Foo of Foo4833
    | Bar

[<RequireQualifiedAccess>]
module Foo4834 =
    let foo: Foo4834 = Foo4834.Foo Foo4833.foo

    let tryGetFoo (foo: Foo4834) : Foo4833 option =
        match foo with
        | Foo4834.Foo foo -> Some foo
        | Foo4834.Bar -> None
