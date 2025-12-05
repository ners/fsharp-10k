namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1185 =
    | Foo of Foo1184
    | Bar

[<RequireQualifiedAccess>]
module Foo1185 =
    let foo: Foo1185 = Foo1185.Foo Foo1184.foo

    let tryGetFoo (foo: Foo1185) : Foo1184 option =
        match foo with
        | Foo1185.Foo foo -> Some foo
        | Foo1185.Bar -> None
