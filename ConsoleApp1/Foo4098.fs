namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4098 =
    | Foo of Foo4097
    | Bar

[<RequireQualifiedAccess>]
module Foo4098 =
    let foo: Foo4098 = Foo4098.Foo Foo4097.foo

    let tryGetFoo (foo: Foo4098) : Foo4097 option =
        match foo with
        | Foo4098.Foo foo -> Some foo
        | Foo4098.Bar -> None
