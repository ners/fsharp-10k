namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4333 =
    | Foo of Foo4332
    | Bar

[<RequireQualifiedAccess>]
module Foo4333 =
    let foo: Foo4333 = Foo4333.Foo Foo4332.foo

    let tryGetFoo (foo: Foo4333) : Foo4332 option =
        match foo with
        | Foo4333.Foo foo -> Some foo
        | Foo4333.Bar -> None
