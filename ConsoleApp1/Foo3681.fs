namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3681 =
    | Foo of Foo3680
    | Bar

[<RequireQualifiedAccess>]
module Foo3681 =
    let foo: Foo3681 = Foo3681.Foo Foo3680.foo

    let tryGetFoo (foo: Foo3681) : Foo3680 option =
        match foo with
        | Foo3681.Foo foo -> Some foo
        | Foo3681.Bar -> None
