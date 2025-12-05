namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3895 =
    | Foo of Foo3894
    | Bar

[<RequireQualifiedAccess>]
module Foo3895 =
    let foo: Foo3895 = Foo3895.Foo Foo3894.foo

    let tryGetFoo (foo: Foo3895) : Foo3894 option =
        match foo with
        | Foo3895.Foo foo -> Some foo
        | Foo3895.Bar -> None
