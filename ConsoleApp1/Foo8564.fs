namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8564 =
    | Foo of Foo8563
    | Bar

[<RequireQualifiedAccess>]
module Foo8564 =
    let foo: Foo8564 = Foo8564.Foo Foo8563.foo

    let tryGetFoo (foo: Foo8564) : Foo8563 option =
        match foo with
        | Foo8564.Foo foo -> Some foo
        | Foo8564.Bar -> None
