namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1877 =
    | Foo of Foo1876
    | Bar

[<RequireQualifiedAccess>]
module Foo1877 =
    let foo: Foo1877 = Foo1877.Foo Foo1876.foo

    let tryGetFoo (foo: Foo1877) : Foo1876 option =
        match foo with
        | Foo1877.Foo foo -> Some foo
        | Foo1877.Bar -> None
