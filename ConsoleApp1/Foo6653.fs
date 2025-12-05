namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6653 =
    | Foo of Foo6652
    | Bar

[<RequireQualifiedAccess>]
module Foo6653 =
    let foo: Foo6653 = Foo6653.Foo Foo6652.foo

    let tryGetFoo (foo: Foo6653) : Foo6652 option =
        match foo with
        | Foo6653.Foo foo -> Some foo
        | Foo6653.Bar -> None
