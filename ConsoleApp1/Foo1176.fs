namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1176 =
    | Foo of Foo1175
    | Bar

[<RequireQualifiedAccess>]
module Foo1176 =
    let foo: Foo1176 = Foo1176.Foo Foo1175.foo

    let tryGetFoo (foo: Foo1176) : Foo1175 option =
        match foo with
        | Foo1176.Foo foo -> Some foo
        | Foo1176.Bar -> None
