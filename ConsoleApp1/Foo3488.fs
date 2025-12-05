namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3488 =
    | Foo of Foo3487
    | Bar

[<RequireQualifiedAccess>]
module Foo3488 =
    let foo: Foo3488 = Foo3488.Foo Foo3487.foo

    let tryGetFoo (foo: Foo3488) : Foo3487 option =
        match foo with
        | Foo3488.Foo foo -> Some foo
        | Foo3488.Bar -> None
