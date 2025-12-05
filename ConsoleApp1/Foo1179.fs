namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1179 =
    | Foo of Foo1178
    | Bar

[<RequireQualifiedAccess>]
module Foo1179 =
    let foo: Foo1179 = Foo1179.Foo Foo1178.foo

    let tryGetFoo (foo: Foo1179) : Foo1178 option =
        match foo with
        | Foo1179.Foo foo -> Some foo
        | Foo1179.Bar -> None
