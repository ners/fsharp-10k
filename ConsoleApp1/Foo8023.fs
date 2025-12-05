namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8023 =
    | Foo of Foo8022
    | Bar

[<RequireQualifiedAccess>]
module Foo8023 =
    let foo: Foo8023 = Foo8023.Foo Foo8022.foo

    let tryGetFoo (foo: Foo8023) : Foo8022 option =
        match foo with
        | Foo8023.Foo foo -> Some foo
        | Foo8023.Bar -> None
