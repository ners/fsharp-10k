namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3552 =
    | Foo of Foo3551
    | Bar

[<RequireQualifiedAccess>]
module Foo3552 =
    let foo: Foo3552 = Foo3552.Foo Foo3551.foo

    let tryGetFoo (foo: Foo3552) : Foo3551 option =
        match foo with
        | Foo3552.Foo foo -> Some foo
        | Foo3552.Bar -> None
