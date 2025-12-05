namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1167 =
    | Foo of Foo1166
    | Bar

[<RequireQualifiedAccess>]
module Foo1167 =
    let foo: Foo1167 = Foo1167.Foo Foo1166.foo

    let tryGetFoo (foo: Foo1167) : Foo1166 option =
        match foo with
        | Foo1167.Foo foo -> Some foo
        | Foo1167.Bar -> None
