namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4978 =
    | Foo of Foo4977
    | Bar

[<RequireQualifiedAccess>]
module Foo4978 =
    let foo: Foo4978 = Foo4978.Foo Foo4977.foo

    let tryGetFoo (foo: Foo4978) : Foo4977 option =
        match foo with
        | Foo4978.Foo foo -> Some foo
        | Foo4978.Bar -> None
