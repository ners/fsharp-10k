namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4486 =
    | Foo of Foo4485
    | Bar

[<RequireQualifiedAccess>]
module Foo4486 =
    let foo: Foo4486 = Foo4486.Foo Foo4485.foo

    let tryGetFoo (foo: Foo4486) : Foo4485 option =
        match foo with
        | Foo4486.Foo foo -> Some foo
        | Foo4486.Bar -> None
