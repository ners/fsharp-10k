namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3093 =
    | Foo of Foo3092
    | Bar

[<RequireQualifiedAccess>]
module Foo3093 =
    let foo: Foo3093 = Foo3093.Foo Foo3092.foo

    let tryGetFoo (foo: Foo3093) : Foo3092 option =
        match foo with
        | Foo3093.Foo foo -> Some foo
        | Foo3093.Bar -> None
