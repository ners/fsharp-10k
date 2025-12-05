namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4026 =
    | Foo of Foo4025
    | Bar

[<RequireQualifiedAccess>]
module Foo4026 =
    let foo: Foo4026 = Foo4026.Foo Foo4025.foo

    let tryGetFoo (foo: Foo4026) : Foo4025 option =
        match foo with
        | Foo4026.Foo foo -> Some foo
        | Foo4026.Bar -> None
