namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1135 =
    | Foo of Foo1134
    | Bar

[<RequireQualifiedAccess>]
module Foo1135 =
    let foo: Foo1135 = Foo1135.Foo Foo1134.foo

    let tryGetFoo (foo: Foo1135) : Foo1134 option =
        match foo with
        | Foo1135.Foo foo -> Some foo
        | Foo1135.Bar -> None
