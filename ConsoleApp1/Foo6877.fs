namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6877 =
    | Foo of Foo6876
    | Bar

[<RequireQualifiedAccess>]
module Foo6877 =
    let foo: Foo6877 = Foo6877.Foo Foo6876.foo

    let tryGetFoo (foo: Foo6877) : Foo6876 option =
        match foo with
        | Foo6877.Foo foo -> Some foo
        | Foo6877.Bar -> None
