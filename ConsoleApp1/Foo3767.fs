namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3767 =
    | Foo of Foo3766
    | Bar

[<RequireQualifiedAccess>]
module Foo3767 =
    let foo: Foo3767 = Foo3767.Foo Foo3766.foo

    let tryGetFoo (foo: Foo3767) : Foo3766 option =
        match foo with
        | Foo3767.Foo foo -> Some foo
        | Foo3767.Bar -> None
