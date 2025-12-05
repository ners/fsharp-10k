namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4447 =
    | Foo of Foo4446
    | Bar

[<RequireQualifiedAccess>]
module Foo4447 =
    let foo: Foo4447 = Foo4447.Foo Foo4446.foo

    let tryGetFoo (foo: Foo4447) : Foo4446 option =
        match foo with
        | Foo4447.Foo foo -> Some foo
        | Foo4447.Bar -> None
