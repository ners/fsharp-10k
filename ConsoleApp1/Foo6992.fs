namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6992 =
    | Foo of Foo6991
    | Bar

[<RequireQualifiedAccess>]
module Foo6992 =
    let foo: Foo6992 = Foo6992.Foo Foo6991.foo

    let tryGetFoo (foo: Foo6992) : Foo6991 option =
        match foo with
        | Foo6992.Foo foo -> Some foo
        | Foo6992.Bar -> None
