namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1271 =
    | Foo of Foo1270
    | Bar

[<RequireQualifiedAccess>]
module Foo1271 =
    let foo: Foo1271 = Foo1271.Foo Foo1270.foo

    let tryGetFoo (foo: Foo1271) : Foo1270 option =
        match foo with
        | Foo1271.Foo foo -> Some foo
        | Foo1271.Bar -> None
