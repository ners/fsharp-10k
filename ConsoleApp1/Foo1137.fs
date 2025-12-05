namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1137 =
    | Foo of Foo1136
    | Bar

[<RequireQualifiedAccess>]
module Foo1137 =
    let foo: Foo1137 = Foo1137.Foo Foo1136.foo

    let tryGetFoo (foo: Foo1137) : Foo1136 option =
        match foo with
        | Foo1137.Foo foo -> Some foo
        | Foo1137.Bar -> None
