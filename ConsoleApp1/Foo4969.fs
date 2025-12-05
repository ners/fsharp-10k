namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4969 =
    | Foo of Foo4968
    | Bar

[<RequireQualifiedAccess>]
module Foo4969 =
    let foo: Foo4969 = Foo4969.Foo Foo4968.foo

    let tryGetFoo (foo: Foo4969) : Foo4968 option =
        match foo with
        | Foo4969.Foo foo -> Some foo
        | Foo4969.Bar -> None
