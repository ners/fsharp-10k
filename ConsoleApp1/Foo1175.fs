namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1175 =
    | Foo of Foo1174
    | Bar

[<RequireQualifiedAccess>]
module Foo1175 =
    let foo: Foo1175 = Foo1175.Foo Foo1174.foo

    let tryGetFoo (foo: Foo1175) : Foo1174 option =
        match foo with
        | Foo1175.Foo foo -> Some foo
        | Foo1175.Bar -> None
