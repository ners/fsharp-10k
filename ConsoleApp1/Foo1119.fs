namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1119 =
    | Foo of Foo1118
    | Bar

[<RequireQualifiedAccess>]
module Foo1119 =
    let foo: Foo1119 = Foo1119.Foo Foo1118.foo

    let tryGetFoo (foo: Foo1119) : Foo1118 option =
        match foo with
        | Foo1119.Foo foo -> Some foo
        | Foo1119.Bar -> None
