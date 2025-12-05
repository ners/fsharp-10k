namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1139 =
    | Foo of Foo1138
    | Bar

[<RequireQualifiedAccess>]
module Foo1139 =
    let foo: Foo1139 = Foo1139.Foo Foo1138.foo

    let tryGetFoo (foo: Foo1139) : Foo1138 option =
        match foo with
        | Foo1139.Foo foo -> Some foo
        | Foo1139.Bar -> None
