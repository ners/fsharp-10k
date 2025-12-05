namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1138 =
    | Foo of Foo1137
    | Bar

[<RequireQualifiedAccess>]
module Foo1138 =
    let foo: Foo1138 = Foo1138.Foo Foo1137.foo

    let tryGetFoo (foo: Foo1138) : Foo1137 option =
        match foo with
        | Foo1138.Foo foo -> Some foo
        | Foo1138.Bar -> None
