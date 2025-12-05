namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3734 =
    | Foo of Foo3733
    | Bar

[<RequireQualifiedAccess>]
module Foo3734 =
    let foo: Foo3734 = Foo3734.Foo Foo3733.foo

    let tryGetFoo (foo: Foo3734) : Foo3733 option =
        match foo with
        | Foo3734.Foo foo -> Some foo
        | Foo3734.Bar -> None
