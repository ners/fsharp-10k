namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1097 =
    | Foo of Foo1096
    | Bar

[<RequireQualifiedAccess>]
module Foo1097 =
    let foo: Foo1097 = Foo1097.Foo Foo1096.foo

    let tryGetFoo (foo: Foo1097) : Foo1096 option =
        match foo with
        | Foo1097.Foo foo -> Some foo
        | Foo1097.Bar -> None
