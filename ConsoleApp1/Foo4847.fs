namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4847 =
    | Foo of Foo4846
    | Bar

[<RequireQualifiedAccess>]
module Foo4847 =
    let foo: Foo4847 = Foo4847.Foo Foo4846.foo

    let tryGetFoo (foo: Foo4847) : Foo4846 option =
        match foo with
        | Foo4847.Foo foo -> Some foo
        | Foo4847.Bar -> None
