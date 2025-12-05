namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1184 =
    | Foo of Foo1183
    | Bar

[<RequireQualifiedAccess>]
module Foo1184 =
    let foo: Foo1184 = Foo1184.Foo Foo1183.foo

    let tryGetFoo (foo: Foo1184) : Foo1183 option =
        match foo with
        | Foo1184.Foo foo -> Some foo
        | Foo1184.Bar -> None
