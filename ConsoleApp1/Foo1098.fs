namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1098 =
    | Foo of Foo1097
    | Bar

[<RequireQualifiedAccess>]
module Foo1098 =
    let foo: Foo1098 = Foo1098.Foo Foo1097.foo

    let tryGetFoo (foo: Foo1098) : Foo1097 option =
        match foo with
        | Foo1098.Foo foo -> Some foo
        | Foo1098.Bar -> None
