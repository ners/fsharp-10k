namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6553 =
    | Foo of Foo6552
    | Bar

[<RequireQualifiedAccess>]
module Foo6553 =
    let foo: Foo6553 = Foo6553.Foo Foo6552.foo

    let tryGetFoo (foo: Foo6553) : Foo6552 option =
        match foo with
        | Foo6553.Foo foo -> Some foo
        | Foo6553.Bar -> None
