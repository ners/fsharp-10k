namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5023 =
    | Foo of Foo5022
    | Bar

[<RequireQualifiedAccess>]
module Foo5023 =
    let foo: Foo5023 = Foo5023.Foo Foo5022.foo

    let tryGetFoo (foo: Foo5023) : Foo5022 option =
        match foo with
        | Foo5023.Foo foo -> Some foo
        | Foo5023.Bar -> None
