namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3623 =
    | Foo of Foo3622
    | Bar

[<RequireQualifiedAccess>]
module Foo3623 =
    let foo: Foo3623 = Foo3623.Foo Foo3622.foo

    let tryGetFoo (foo: Foo3623) : Foo3622 option =
        match foo with
        | Foo3623.Foo foo -> Some foo
        | Foo3623.Bar -> None
