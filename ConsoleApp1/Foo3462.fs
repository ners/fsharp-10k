namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3462 =
    | Foo of Foo3461
    | Bar

[<RequireQualifiedAccess>]
module Foo3462 =
    let foo: Foo3462 = Foo3462.Foo Foo3461.foo

    let tryGetFoo (foo: Foo3462) : Foo3461 option =
        match foo with
        | Foo3462.Foo foo -> Some foo
        | Foo3462.Bar -> None
