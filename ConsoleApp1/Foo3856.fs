namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3856 =
    | Foo of Foo3855
    | Bar

[<RequireQualifiedAccess>]
module Foo3856 =
    let foo: Foo3856 = Foo3856.Foo Foo3855.foo

    let tryGetFoo (foo: Foo3856) : Foo3855 option =
        match foo with
        | Foo3856.Foo foo -> Some foo
        | Foo3856.Bar -> None
