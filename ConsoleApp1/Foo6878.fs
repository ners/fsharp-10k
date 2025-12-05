namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6878 =
    | Foo of Foo6877
    | Bar

[<RequireQualifiedAccess>]
module Foo6878 =
    let foo: Foo6878 = Foo6878.Foo Foo6877.foo

    let tryGetFoo (foo: Foo6878) : Foo6877 option =
        match foo with
        | Foo6878.Foo foo -> Some foo
        | Foo6878.Bar -> None
