namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1127 =
    | Foo of Foo1126
    | Bar

[<RequireQualifiedAccess>]
module Foo1127 =
    let foo: Foo1127 = Foo1127.Foo Foo1126.foo

    let tryGetFoo (foo: Foo1127) : Foo1126 option =
        match foo with
        | Foo1127.Foo foo -> Some foo
        | Foo1127.Bar -> None
