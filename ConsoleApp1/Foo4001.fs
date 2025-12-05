namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4001 =
    | Foo of Foo4000
    | Bar

[<RequireQualifiedAccess>]
module Foo4001 =
    let foo: Foo4001 = Foo4001.Foo Foo4000.foo

    let tryGetFoo (foo: Foo4001) : Foo4000 option =
        match foo with
        | Foo4001.Foo foo -> Some foo
        | Foo4001.Bar -> None
