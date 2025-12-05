namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8696 =
    | Foo of Foo8695
    | Bar

[<RequireQualifiedAccess>]
module Foo8696 =
    let foo: Foo8696 = Foo8696.Foo Foo8695.foo

    let tryGetFoo (foo: Foo8696) : Foo8695 option =
        match foo with
        | Foo8696.Foo foo -> Some foo
        | Foo8696.Bar -> None
