namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4025 =
    | Foo of Foo4024
    | Bar

[<RequireQualifiedAccess>]
module Foo4025 =
    let foo: Foo4025 = Foo4025.Foo Foo4024.foo

    let tryGetFoo (foo: Foo4025) : Foo4024 option =
        match foo with
        | Foo4025.Foo foo -> Some foo
        | Foo4025.Bar -> None
