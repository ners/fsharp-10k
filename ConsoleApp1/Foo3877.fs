namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3877 =
    | Foo of Foo3876
    | Bar

[<RequireQualifiedAccess>]
module Foo3877 =
    let foo: Foo3877 = Foo3877.Foo Foo3876.foo

    let tryGetFoo (foo: Foo3877) : Foo3876 option =
        match foo with
        | Foo3877.Foo foo -> Some foo
        | Foo3877.Bar -> None
