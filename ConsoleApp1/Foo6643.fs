namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6643 =
    | Foo of Foo6642
    | Bar

[<RequireQualifiedAccess>]
module Foo6643 =
    let foo: Foo6643 = Foo6643.Foo Foo6642.foo

    let tryGetFoo (foo: Foo6643) : Foo6642 option =
        match foo with
        | Foo6643.Foo foo -> Some foo
        | Foo6643.Bar -> None
