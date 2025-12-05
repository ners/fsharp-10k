namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4394 =
    | Foo of Foo4393
    | Bar

[<RequireQualifiedAccess>]
module Foo4394 =
    let foo: Foo4394 = Foo4394.Foo Foo4393.foo

    let tryGetFoo (foo: Foo4394) : Foo4393 option =
        match foo with
        | Foo4394.Foo foo -> Some foo
        | Foo4394.Bar -> None
