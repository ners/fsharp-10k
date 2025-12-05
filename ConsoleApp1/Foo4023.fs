namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4023 =
    | Foo of Foo4022
    | Bar

[<RequireQualifiedAccess>]
module Foo4023 =
    let foo: Foo4023 = Foo4023.Foo Foo4022.foo

    let tryGetFoo (foo: Foo4023) : Foo4022 option =
        match foo with
        | Foo4023.Foo foo -> Some foo
        | Foo4023.Bar -> None
