namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4989 =
    | Foo of Foo4988
    | Bar

[<RequireQualifiedAccess>]
module Foo4989 =
    let foo: Foo4989 = Foo4989.Foo Foo4988.foo

    let tryGetFoo (foo: Foo4989) : Foo4988 option =
        match foo with
        | Foo4989.Foo foo -> Some foo
        | Foo4989.Bar -> None
