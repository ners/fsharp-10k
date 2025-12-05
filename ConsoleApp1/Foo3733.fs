namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3733 =
    | Foo of Foo3732
    | Bar

[<RequireQualifiedAccess>]
module Foo3733 =
    let foo: Foo3733 = Foo3733.Foo Foo3732.foo

    let tryGetFoo (foo: Foo3733) : Foo3732 option =
        match foo with
        | Foo3733.Foo foo -> Some foo
        | Foo3733.Bar -> None
