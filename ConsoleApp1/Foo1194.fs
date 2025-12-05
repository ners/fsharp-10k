namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1194 =
    | Foo of Foo1193
    | Bar

[<RequireQualifiedAccess>]
module Foo1194 =
    let foo: Foo1194 = Foo1194.Foo Foo1193.foo

    let tryGetFoo (foo: Foo1194) : Foo1193 option =
        match foo with
        | Foo1194.Foo foo -> Some foo
        | Foo1194.Bar -> None
