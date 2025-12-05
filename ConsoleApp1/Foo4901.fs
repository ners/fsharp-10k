namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4901 =
    | Foo of Foo4900
    | Bar

[<RequireQualifiedAccess>]
module Foo4901 =
    let foo: Foo4901 = Foo4901.Foo Foo4900.foo

    let tryGetFoo (foo: Foo4901) : Foo4900 option =
        match foo with
        | Foo4901.Foo foo -> Some foo
        | Foo4901.Bar -> None
