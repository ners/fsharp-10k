namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3990 =
    | Foo of Foo3989
    | Bar

[<RequireQualifiedAccess>]
module Foo3990 =
    let foo: Foo3990 = Foo3990.Foo Foo3989.foo

    let tryGetFoo (foo: Foo3990) : Foo3989 option =
        match foo with
        | Foo3990.Foo foo -> Some foo
        | Foo3990.Bar -> None
