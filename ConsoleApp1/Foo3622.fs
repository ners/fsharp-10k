namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3622 =
    | Foo of Foo3621
    | Bar

[<RequireQualifiedAccess>]
module Foo3622 =
    let foo: Foo3622 = Foo3622.Foo Foo3621.foo

    let tryGetFoo (foo: Foo3622) : Foo3621 option =
        match foo with
        | Foo3622.Foo foo -> Some foo
        | Foo3622.Bar -> None
