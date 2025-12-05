namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4554 =
    | Foo of Foo4553
    | Bar

[<RequireQualifiedAccess>]
module Foo4554 =
    let foo: Foo4554 = Foo4554.Foo Foo4553.foo

    let tryGetFoo (foo: Foo4554) : Foo4553 option =
        match foo with
        | Foo4554.Foo foo -> Some foo
        | Foo4554.Bar -> None
