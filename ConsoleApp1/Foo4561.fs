namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4561 =
    | Foo of Foo4560
    | Bar

[<RequireQualifiedAccess>]
module Foo4561 =
    let foo: Foo4561 = Foo4561.Foo Foo4560.foo

    let tryGetFoo (foo: Foo4561) : Foo4560 option =
        match foo with
        | Foo4561.Foo foo -> Some foo
        | Foo4561.Bar -> None
