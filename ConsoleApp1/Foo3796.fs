namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3796 =
    | Foo of Foo3795
    | Bar

[<RequireQualifiedAccess>]
module Foo3796 =
    let foo: Foo3796 = Foo3796.Foo Foo3795.foo

    let tryGetFoo (foo: Foo3796) : Foo3795 option =
        match foo with
        | Foo3796.Foo foo -> Some foo
        | Foo3796.Bar -> None
