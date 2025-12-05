namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6571 =
    | Foo of Foo6570
    | Bar

[<RequireQualifiedAccess>]
module Foo6571 =
    let foo: Foo6571 = Foo6571.Foo Foo6570.foo

    let tryGetFoo (foo: Foo6571) : Foo6570 option =
        match foo with
        | Foo6571.Foo foo -> Some foo
        | Foo6571.Bar -> None
