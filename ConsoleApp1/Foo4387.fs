namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4387 =
    | Foo of Foo4386
    | Bar

[<RequireQualifiedAccess>]
module Foo4387 =
    let foo: Foo4387 = Foo4387.Foo Foo4386.foo

    let tryGetFoo (foo: Foo4387) : Foo4386 option =
        match foo with
        | Foo4387.Foo foo -> Some foo
        | Foo4387.Bar -> None
