namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6778 =
    | Foo of Foo6777
    | Bar

[<RequireQualifiedAccess>]
module Foo6778 =
    let foo: Foo6778 = Foo6778.Foo Foo6777.foo

    let tryGetFoo (foo: Foo6778) : Foo6777 option =
        match foo with
        | Foo6778.Foo foo -> Some foo
        | Foo6778.Bar -> None
