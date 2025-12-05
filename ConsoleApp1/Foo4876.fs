namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4876 =
    | Foo of Foo4875
    | Bar

[<RequireQualifiedAccess>]
module Foo4876 =
    let foo: Foo4876 = Foo4876.Foo Foo4875.foo

    let tryGetFoo (foo: Foo4876) : Foo4875 option =
        match foo with
        | Foo4876.Foo foo -> Some foo
        | Foo4876.Bar -> None
