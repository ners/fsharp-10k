namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4259 =
    | Foo of Foo4258
    | Bar

[<RequireQualifiedAccess>]
module Foo4259 =
    let foo: Foo4259 = Foo4259.Foo Foo4258.foo

    let tryGetFoo (foo: Foo4259) : Foo4258 option =
        match foo with
        | Foo4259.Foo foo -> Some foo
        | Foo4259.Bar -> None
