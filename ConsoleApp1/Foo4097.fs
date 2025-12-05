namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4097 =
    | Foo of Foo4096
    | Bar

[<RequireQualifiedAccess>]
module Foo4097 =
    let foo: Foo4097 = Foo4097.Foo Foo4096.foo

    let tryGetFoo (foo: Foo4097) : Foo4096 option =
        match foo with
        | Foo4097.Foo foo -> Some foo
        | Foo4097.Bar -> None
