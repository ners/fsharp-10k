namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3496 =
    | Foo of Foo3495
    | Bar

[<RequireQualifiedAccess>]
module Foo3496 =
    let foo: Foo3496 = Foo3496.Foo Foo3495.foo

    let tryGetFoo (foo: Foo3496) : Foo3495 option =
        match foo with
        | Foo3496.Foo foo -> Some foo
        | Foo3496.Bar -> None
