namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4027 =
    | Foo of Foo4026
    | Bar

[<RequireQualifiedAccess>]
module Foo4027 =
    let foo: Foo4027 = Foo4027.Foo Foo4026.foo

    let tryGetFoo (foo: Foo4027) : Foo4026 option =
        match foo with
        | Foo4027.Foo foo -> Some foo
        | Foo4027.Bar -> None
