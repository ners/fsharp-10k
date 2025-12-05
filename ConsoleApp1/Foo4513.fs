namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4513 =
    | Foo of Foo4512
    | Bar

[<RequireQualifiedAccess>]
module Foo4513 =
    let foo: Foo4513 = Foo4513.Foo Foo4512.foo

    let tryGetFoo (foo: Foo4513) : Foo4512 option =
        match foo with
        | Foo4513.Foo foo -> Some foo
        | Foo4513.Bar -> None
