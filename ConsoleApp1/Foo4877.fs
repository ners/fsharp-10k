namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4877 =
    | Foo of Foo4876
    | Bar

[<RequireQualifiedAccess>]
module Foo4877 =
    let foo: Foo4877 = Foo4877.Foo Foo4876.foo

    let tryGetFoo (foo: Foo4877) : Foo4876 option =
        match foo with
        | Foo4877.Foo foo -> Some foo
        | Foo4877.Bar -> None
