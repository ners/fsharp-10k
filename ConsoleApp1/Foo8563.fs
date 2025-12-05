namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8563 =
    | Foo of Foo8562
    | Bar

[<RequireQualifiedAccess>]
module Foo8563 =
    let foo: Foo8563 = Foo8563.Foo Foo8562.foo

    let tryGetFoo (foo: Foo8563) : Foo8562 option =
        match foo with
        | Foo8563.Foo foo -> Some foo
        | Foo8563.Bar -> None
