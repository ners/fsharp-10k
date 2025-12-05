namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4833 =
    | Foo of Foo4832
    | Bar

[<RequireQualifiedAccess>]
module Foo4833 =
    let foo: Foo4833 = Foo4833.Foo Foo4832.foo

    let tryGetFoo (foo: Foo4833) : Foo4832 option =
        match foo with
        | Foo4833.Foo foo -> Some foo
        | Foo4833.Bar -> None
