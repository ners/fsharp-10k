namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4664 =
    | Foo of Foo4663
    | Bar

[<RequireQualifiedAccess>]
module Foo4664 =
    let foo: Foo4664 = Foo4664.Foo Foo4663.foo

    let tryGetFoo (foo: Foo4664) : Foo4663 option =
        match foo with
        | Foo4664.Foo foo -> Some foo
        | Foo4664.Bar -> None
