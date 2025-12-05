namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8894 =
    | Foo of Foo8893
    | Bar

[<RequireQualifiedAccess>]
module Foo8894 =
    let foo: Foo8894 = Foo8894.Foo Foo8893.foo

    let tryGetFoo (foo: Foo8894) : Foo8893 option =
        match foo with
        | Foo8894.Foo foo -> Some foo
        | Foo8894.Bar -> None
