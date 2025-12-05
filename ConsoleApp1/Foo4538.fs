namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4538 =
    | Foo of Foo4537
    | Bar

[<RequireQualifiedAccess>]
module Foo4538 =
    let foo: Foo4538 = Foo4538.Foo Foo4537.foo

    let tryGetFoo (foo: Foo4538) : Foo4537 option =
        match foo with
        | Foo4538.Foo foo -> Some foo
        | Foo4538.Bar -> None
