namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1168 =
    | Foo of Foo1167
    | Bar

[<RequireQualifiedAccess>]
module Foo1168 =
    let foo: Foo1168 = Foo1168.Foo Foo1167.foo

    let tryGetFoo (foo: Foo1168) : Foo1167 option =
        match foo with
        | Foo1168.Foo foo -> Some foo
        | Foo1168.Bar -> None
