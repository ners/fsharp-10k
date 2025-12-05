namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3007 =
    | Foo of Foo3006
    | Bar

[<RequireQualifiedAccess>]
module Foo3007 =
    let foo: Foo3007 = Foo3007.Foo Foo3006.foo

    let tryGetFoo (foo: Foo3007) : Foo3006 option =
        match foo with
        | Foo3007.Foo foo -> Some foo
        | Foo3007.Bar -> None
