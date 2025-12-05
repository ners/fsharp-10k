namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4827 =
    | Foo of Foo4826
    | Bar

[<RequireQualifiedAccess>]
module Foo4827 =
    let foo: Foo4827 = Foo4827.Foo Foo4826.foo

    let tryGetFoo (foo: Foo4827) : Foo4826 option =
        match foo with
        | Foo4827.Foo foo -> Some foo
        | Foo4827.Bar -> None
