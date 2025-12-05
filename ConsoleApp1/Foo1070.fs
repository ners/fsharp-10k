namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1070 =
    | Foo of Foo1069
    | Bar

[<RequireQualifiedAccess>]
module Foo1070 =
    let foo: Foo1070 = Foo1070.Foo Foo1069.foo

    let tryGetFoo (foo: Foo1070) : Foo1069 option =
        match foo with
        | Foo1070.Foo foo -> Some foo
        | Foo1070.Bar -> None
