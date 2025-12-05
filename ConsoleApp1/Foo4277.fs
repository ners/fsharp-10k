namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4277 =
    | Foo of Foo4276
    | Bar

[<RequireQualifiedAccess>]
module Foo4277 =
    let foo: Foo4277 = Foo4277.Foo Foo4276.foo

    let tryGetFoo (foo: Foo4277) : Foo4276 option =
        match foo with
        | Foo4277.Foo foo -> Some foo
        | Foo4277.Bar -> None
