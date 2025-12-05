namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6779 =
    | Foo of Foo6778
    | Bar

[<RequireQualifiedAccess>]
module Foo6779 =
    let foo: Foo6779 = Foo6779.Foo Foo6778.foo

    let tryGetFoo (foo: Foo6779) : Foo6778 option =
        match foo with
        | Foo6779.Foo foo -> Some foo
        | Foo6779.Bar -> None
