namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4826 =
    | Foo of Foo4825
    | Bar

[<RequireQualifiedAccess>]
module Foo4826 =
    let foo: Foo4826 = Foo4826.Foo Foo4825.foo

    let tryGetFoo (foo: Foo4826) : Foo4825 option =
        match foo with
        | Foo4826.Foo foo -> Some foo
        | Foo4826.Bar -> None
