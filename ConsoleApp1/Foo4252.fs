namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4252 =
    | Foo of Foo4251
    | Bar

[<RequireQualifiedAccess>]
module Foo4252 =
    let foo: Foo4252 = Foo4252.Foo Foo4251.foo

    let tryGetFoo (foo: Foo4252) : Foo4251 option =
        match foo with
        | Foo4252.Foo foo -> Some foo
        | Foo4252.Bar -> None
