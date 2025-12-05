namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1330 =
    | Foo of Foo1329
    | Bar

[<RequireQualifiedAccess>]
module Foo1330 =
    let foo: Foo1330 = Foo1330.Foo Foo1329.foo

    let tryGetFoo (foo: Foo1330) : Foo1329 option =
        match foo with
        | Foo1330.Foo foo -> Some foo
        | Foo1330.Bar -> None
