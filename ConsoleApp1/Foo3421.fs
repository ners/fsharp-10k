namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3421 =
    | Foo of Foo3420
    | Bar

[<RequireQualifiedAccess>]
module Foo3421 =
    let foo: Foo3421 = Foo3421.Foo Foo3420.foo

    let tryGetFoo (foo: Foo3421) : Foo3420 option =
        match foo with
        | Foo3421.Foo foo -> Some foo
        | Foo3421.Bar -> None
