namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3682 =
    | Foo of Foo3681
    | Bar

[<RequireQualifiedAccess>]
module Foo3682 =
    let foo: Foo3682 = Foo3682.Foo Foo3681.foo

    let tryGetFoo (foo: Foo3682) : Foo3681 option =
        match foo with
        | Foo3682.Foo foo -> Some foo
        | Foo3682.Bar -> None
