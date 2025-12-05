namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6971 =
    | Foo of Foo6970
    | Bar

[<RequireQualifiedAccess>]
module Foo6971 =
    let foo: Foo6971 = Foo6971.Foo Foo6970.foo

    let tryGetFoo (foo: Foo6971) : Foo6970 option =
        match foo with
        | Foo6971.Foo foo -> Some foo
        | Foo6971.Bar -> None
