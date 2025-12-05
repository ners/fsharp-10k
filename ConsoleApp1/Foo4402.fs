namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4402 =
    | Foo of Foo4401
    | Bar

[<RequireQualifiedAccess>]
module Foo4402 =
    let foo: Foo4402 = Foo4402.Foo Foo4401.foo

    let tryGetFoo (foo: Foo4402) : Foo4401 option =
        match foo with
        | Foo4402.Foo foo -> Some foo
        | Foo4402.Bar -> None
