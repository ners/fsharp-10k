namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4536 =
    | Foo of Foo4535
    | Bar

[<RequireQualifiedAccess>]
module Foo4536 =
    let foo: Foo4536 = Foo4536.Foo Foo4535.foo

    let tryGetFoo (foo: Foo4536) : Foo4535 option =
        match foo with
        | Foo4536.Foo foo -> Some foo
        | Foo4536.Bar -> None
