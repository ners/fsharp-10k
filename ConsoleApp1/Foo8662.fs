namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8662 =
    | Foo of Foo8661
    | Bar

[<RequireQualifiedAccess>]
module Foo8662 =
    let foo: Foo8662 = Foo8662.Foo Foo8661.foo

    let tryGetFoo (foo: Foo8662) : Foo8661 option =
        match foo with
        | Foo8662.Foo foo -> Some foo
        | Foo8662.Bar -> None
