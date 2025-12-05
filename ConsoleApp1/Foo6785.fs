namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6785 =
    | Foo of Foo6784
    | Bar

[<RequireQualifiedAccess>]
module Foo6785 =
    let foo: Foo6785 = Foo6785.Foo Foo6784.foo

    let tryGetFoo (foo: Foo6785) : Foo6784 option =
        match foo with
        | Foo6785.Foo foo -> Some foo
        | Foo6785.Bar -> None
