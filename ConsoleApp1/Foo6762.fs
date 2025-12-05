namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6762 =
    | Foo of Foo6761
    | Bar

[<RequireQualifiedAccess>]
module Foo6762 =
    let foo: Foo6762 = Foo6762.Foo Foo6761.foo

    let tryGetFoo (foo: Foo6762) : Foo6761 option =
        match foo with
        | Foo6762.Foo foo -> Some foo
        | Foo6762.Bar -> None
