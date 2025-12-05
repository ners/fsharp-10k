namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3766 =
    | Foo of Foo3765
    | Bar

[<RequireQualifiedAccess>]
module Foo3766 =
    let foo: Foo3766 = Foo3766.Foo Foo3765.foo

    let tryGetFoo (foo: Foo3766) : Foo3765 option =
        match foo with
        | Foo3766.Foo foo -> Some foo
        | Foo3766.Bar -> None
