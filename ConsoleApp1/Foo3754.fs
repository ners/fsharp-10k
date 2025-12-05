namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3754 =
    | Foo of Foo3753
    | Bar

[<RequireQualifiedAccess>]
module Foo3754 =
    let foo: Foo3754 = Foo3754.Foo Foo3753.foo

    let tryGetFoo (foo: Foo3754) : Foo3753 option =
        match foo with
        | Foo3754.Foo foo -> Some foo
        | Foo3754.Bar -> None
