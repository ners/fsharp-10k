namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6765 =
    | Foo of Foo6764
    | Bar

[<RequireQualifiedAccess>]
module Foo6765 =
    let foo: Foo6765 = Foo6765.Foo Foo6764.foo

    let tryGetFoo (foo: Foo6765) : Foo6764 option =
        match foo with
        | Foo6765.Foo foo -> Some foo
        | Foo6765.Bar -> None
