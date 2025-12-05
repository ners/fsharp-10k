namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6552 =
    | Foo of Foo6551
    | Bar

[<RequireQualifiedAccess>]
module Foo6552 =
    let foo: Foo6552 = Foo6552.Foo Foo6551.foo

    let tryGetFoo (foo: Foo6552) : Foo6551 option =
        match foo with
        | Foo6552.Foo foo -> Some foo
        | Foo6552.Bar -> None
