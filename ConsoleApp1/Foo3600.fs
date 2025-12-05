namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3600 =
    | Foo of Foo3599
    | Bar

[<RequireQualifiedAccess>]
module Foo3600 =
    let foo: Foo3600 = Foo3600.Foo Foo3599.foo

    let tryGetFoo (foo: Foo3600) : Foo3599 option =
        match foo with
        | Foo3600.Foo foo -> Some foo
        | Foo3600.Bar -> None
