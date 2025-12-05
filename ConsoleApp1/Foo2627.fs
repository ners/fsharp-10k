namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2627 =
    | Foo of Foo2626
    | Bar

[<RequireQualifiedAccess>]
module Foo2627 =
    let foo: Foo2627 = Foo2627.Foo Foo2626.foo

    let tryGetFoo (foo: Foo2627) : Foo2626 option =
        match foo with
        | Foo2627.Foo foo -> Some foo
        | Foo2627.Bar -> None
