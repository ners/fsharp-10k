namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4403 =
    | Foo of Foo4402
    | Bar

[<RequireQualifiedAccess>]
module Foo4403 =
    let foo: Foo4403 = Foo4403.Foo Foo4402.foo

    let tryGetFoo (foo: Foo4403) : Foo4402 option =
        match foo with
        | Foo4403.Foo foo -> Some foo
        | Foo4403.Bar -> None
