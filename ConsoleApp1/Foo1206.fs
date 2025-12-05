namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1206 =
    | Foo of Foo1205
    | Bar

[<RequireQualifiedAccess>]
module Foo1206 =
    let foo: Foo1206 = Foo1206.Foo Foo1205.foo

    let tryGetFoo (foo: Foo1206) : Foo1205 option =
        match foo with
        | Foo1206.Foo foo -> Some foo
        | Foo1206.Bar -> None
