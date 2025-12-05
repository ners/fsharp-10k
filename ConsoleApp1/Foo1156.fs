namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1156 =
    | Foo of Foo1155
    | Bar

[<RequireQualifiedAccess>]
module Foo1156 =
    let foo: Foo1156 = Foo1156.Foo Foo1155.foo

    let tryGetFoo (foo: Foo1156) : Foo1155 option =
        match foo with
        | Foo1156.Foo foo -> Some foo
        | Foo1156.Bar -> None
