namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1 =
    | Foo of int
    | Bar

[<RequireQualifiedAccess>]
module Foo1 =
    let foo: Foo1 = Foo1.Bar

    let tryGetFoo (foo: Foo1) : int option =
        match foo with
        | Foo1.Foo foo -> Some foo
        | Foo1.Bar -> None
