namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3789 =
    | Foo of Foo3788
    | Bar

[<RequireQualifiedAccess>]
module Foo3789 =
    let foo: Foo3789 = Foo3789.Foo Foo3788.foo

    let tryGetFoo (foo: Foo3789) : Foo3788 option =
        match foo with
        | Foo3789.Foo foo -> Some foo
        | Foo3789.Bar -> None
