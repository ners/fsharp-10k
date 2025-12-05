namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo877 =
    | Foo of Foo876
    | Bar

[<RequireQualifiedAccess>]
module Foo877 =
    let foo: Foo877 = Foo877.Foo Foo876.foo

    let tryGetFoo (foo: Foo877) : Foo876 option =
        match foo with
        | Foo877.Foo foo -> Some foo
        | Foo877.Bar -> None
