namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo876 =
    | Foo of Foo875
    | Bar

[<RequireQualifiedAccess>]
module Foo876 =
    let foo: Foo876 = Foo876.Foo Foo875.foo

    let tryGetFoo (foo: Foo876) : Foo875 option =
        match foo with
        | Foo876.Foo foo -> Some foo
        | Foo876.Bar -> None
