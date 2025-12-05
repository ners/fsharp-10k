namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3650 =
    | Foo of Foo3649
    | Bar

[<RequireQualifiedAccess>]
module Foo3650 =
    let foo: Foo3650 = Foo3650.Foo Foo3649.foo

    let tryGetFoo (foo: Foo3650) : Foo3649 option =
        match foo with
        | Foo3650.Foo foo -> Some foo
        | Foo3650.Bar -> None
