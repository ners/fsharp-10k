namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3651 =
    | Foo of Foo3650
    | Bar

[<RequireQualifiedAccess>]
module Foo3651 =
    let foo: Foo3651 = Foo3651.Foo Foo3650.foo

    let tryGetFoo (foo: Foo3651) : Foo3650 option =
        match foo with
        | Foo3651.Foo foo -> Some foo
        | Foo3651.Bar -> None
