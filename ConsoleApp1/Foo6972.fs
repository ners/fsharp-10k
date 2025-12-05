namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6972 =
    | Foo of Foo6971
    | Bar

[<RequireQualifiedAccess>]
module Foo6972 =
    let foo: Foo6972 = Foo6972.Foo Foo6971.foo

    let tryGetFoo (foo: Foo6972) : Foo6971 option =
        match foo with
        | Foo6972.Foo foo -> Some foo
        | Foo6972.Bar -> None
