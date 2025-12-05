namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1165 =
    | Foo of Foo1164
    | Bar

[<RequireQualifiedAccess>]
module Foo1165 =
    let foo: Foo1165 = Foo1165.Foo Foo1164.foo

    let tryGetFoo (foo: Foo1165) : Foo1164 option =
        match foo with
        | Foo1165.Foo foo -> Some foo
        | Foo1165.Bar -> None
