namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4364 =
    | Foo of Foo4363
    | Bar

[<RequireQualifiedAccess>]
module Foo4364 =
    let foo: Foo4364 = Foo4364.Foo Foo4363.foo

    let tryGetFoo (foo: Foo4364) : Foo4363 option =
        match foo with
        | Foo4364.Foo foo -> Some foo
        | Foo4364.Bar -> None
