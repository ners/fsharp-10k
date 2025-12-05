namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3641 =
    | Foo of Foo3640
    | Bar

[<RequireQualifiedAccess>]
module Foo3641 =
    let foo: Foo3641 = Foo3641.Foo Foo3640.foo

    let tryGetFoo (foo: Foo3641) : Foo3640 option =
        match foo with
        | Foo3641.Foo foo -> Some foo
        | Foo3641.Bar -> None
