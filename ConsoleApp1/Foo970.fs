namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo970 =
    | Foo of Foo969
    | Bar

[<RequireQualifiedAccess>]
module Foo970 =
    let foo: Foo970 = Foo970.Foo Foo969.foo

    let tryGetFoo (foo: Foo970) : Foo969 option =
        match foo with
        | Foo970.Foo foo -> Some foo
        | Foo970.Bar -> None
