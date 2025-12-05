namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3752 =
    | Foo of Foo3751
    | Bar

[<RequireQualifiedAccess>]
module Foo3752 =
    let foo: Foo3752 = Foo3752.Foo Foo3751.foo

    let tryGetFoo (foo: Foo3752) : Foo3751 option =
        match foo with
        | Foo3752.Foo foo -> Some foo
        | Foo3752.Bar -> None
