namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6033 =
    | Foo of Foo6032
    | Bar

[<RequireQualifiedAccess>]
module Foo6033 =
    let foo: Foo6033 = Foo6033.Foo Foo6032.foo

    let tryGetFoo (foo: Foo6033) : Foo6032 option =
        match foo with
        | Foo6033.Foo foo -> Some foo
        | Foo6033.Bar -> None
