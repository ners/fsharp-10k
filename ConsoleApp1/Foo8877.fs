namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8877 =
    | Foo of Foo8876
    | Bar

[<RequireQualifiedAccess>]
module Foo8877 =
    let foo: Foo8877 = Foo8877.Foo Foo8876.foo

    let tryGetFoo (foo: Foo8877) : Foo8876 option =
        match foo with
        | Foo8877.Foo foo -> Some foo
        | Foo8877.Bar -> None
