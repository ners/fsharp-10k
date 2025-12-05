namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3318 =
    | Foo of Foo3317
    | Bar

[<RequireQualifiedAccess>]
module Foo3318 =
    let foo: Foo3318 = Foo3318.Foo Foo3317.foo

    let tryGetFoo (foo: Foo3318) : Foo3317 option =
        match foo with
        | Foo3318.Foo foo -> Some foo
        | Foo3318.Bar -> None
