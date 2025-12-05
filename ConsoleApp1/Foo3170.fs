namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3170 =
    | Foo of Foo3169
    | Bar

[<RequireQualifiedAccess>]
module Foo3170 =
    let foo: Foo3170 = Foo3170.Foo Foo3169.foo

    let tryGetFoo (foo: Foo3170) : Foo3169 option =
        match foo with
        | Foo3170.Foo foo -> Some foo
        | Foo3170.Bar -> None
