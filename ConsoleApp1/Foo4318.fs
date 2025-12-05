namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4318 =
    | Foo of Foo4317
    | Bar

[<RequireQualifiedAccess>]
module Foo4318 =
    let foo: Foo4318 = Foo4318.Foo Foo4317.foo

    let tryGetFoo (foo: Foo4318) : Foo4317 option =
        match foo with
        | Foo4318.Foo foo -> Some foo
        | Foo4318.Bar -> None
