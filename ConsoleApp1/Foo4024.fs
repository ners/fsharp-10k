namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4024 =
    | Foo of Foo4023
    | Bar

[<RequireQualifiedAccess>]
module Foo4024 =
    let foo: Foo4024 = Foo4024.Foo Foo4023.foo

    let tryGetFoo (foo: Foo4024) : Foo4023 option =
        match foo with
        | Foo4024.Foo foo -> Some foo
        | Foo4024.Bar -> None
