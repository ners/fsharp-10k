namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3957 =
    | Foo of Foo3956
    | Bar

[<RequireQualifiedAccess>]
module Foo3957 =
    let foo: Foo3957 = Foo3957.Foo Foo3956.foo

    let tryGetFoo (foo: Foo3957) : Foo3956 option =
        match foo with
        | Foo3957.Foo foo -> Some foo
        | Foo3957.Bar -> None
