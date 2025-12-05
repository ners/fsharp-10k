namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3621 =
    | Foo of Foo3620
    | Bar

[<RequireQualifiedAccess>]
module Foo3621 =
    let foo: Foo3621 = Foo3621.Foo Foo3620.foo

    let tryGetFoo (foo: Foo3621) : Foo3620 option =
        match foo with
        | Foo3621.Foo foo -> Some foo
        | Foo3621.Bar -> None
