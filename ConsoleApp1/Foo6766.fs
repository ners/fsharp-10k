namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6766 =
    | Foo of Foo6765
    | Bar

[<RequireQualifiedAccess>]
module Foo6766 =
    let foo: Foo6766 = Foo6766.Foo Foo6765.foo

    let tryGetFoo (foo: Foo6766) : Foo6765 option =
        match foo with
        | Foo6766.Foo foo -> Some foo
        | Foo6766.Bar -> None
