namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4864 =
    | Foo of Foo4863
    | Bar

[<RequireQualifiedAccess>]
module Foo4864 =
    let foo: Foo4864 = Foo4864.Foo Foo4863.foo

    let tryGetFoo (foo: Foo4864) : Foo4863 option =
        match foo with
        | Foo4864.Foo foo -> Some foo
        | Foo4864.Bar -> None
