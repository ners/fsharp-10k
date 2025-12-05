namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4724 =
    | Foo of Foo4723
    | Bar

[<RequireQualifiedAccess>]
module Foo4724 =
    let foo: Foo4724 = Foo4724.Foo Foo4723.foo

    let tryGetFoo (foo: Foo4724) : Foo4723 option =
        match foo with
        | Foo4724.Foo foo -> Some foo
        | Foo4724.Bar -> None
