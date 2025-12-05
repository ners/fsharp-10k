namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1155 =
    | Foo of Foo1154
    | Bar

[<RequireQualifiedAccess>]
module Foo1155 =
    let foo: Foo1155 = Foo1155.Foo Foo1154.foo

    let tryGetFoo (foo: Foo1155) : Foo1154 option =
        match foo with
        | Foo1155.Foo foo -> Some foo
        | Foo1155.Bar -> None
