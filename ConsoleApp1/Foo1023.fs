namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1023 =
    | Foo of Foo1022
    | Bar

[<RequireQualifiedAccess>]
module Foo1023 =
    let foo: Foo1023 = Foo1023.Foo Foo1022.foo

    let tryGetFoo (foo: Foo1023) : Foo1022 option =
        match foo with
        | Foo1023.Foo foo -> Some foo
        | Foo1023.Bar -> None
