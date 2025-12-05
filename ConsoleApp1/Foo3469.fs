namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3469 =
    | Foo of Foo3468
    | Bar

[<RequireQualifiedAccess>]
module Foo3469 =
    let foo: Foo3469 = Foo3469.Foo Foo3468.foo

    let tryGetFoo (foo: Foo3469) : Foo3468 option =
        match foo with
        | Foo3469.Foo foo -> Some foo
        | Foo3469.Bar -> None
