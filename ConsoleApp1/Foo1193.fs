namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1193 =
    | Foo of Foo1192
    | Bar

[<RequireQualifiedAccess>]
module Foo1193 =
    let foo: Foo1193 = Foo1193.Foo Foo1192.foo

    let tryGetFoo (foo: Foo1193) : Foo1192 option =
        match foo with
        | Foo1193.Foo foo -> Some foo
        | Foo1193.Bar -> None
