namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1128 =
    | Foo of Foo1127
    | Bar

[<RequireQualifiedAccess>]
module Foo1128 =
    let foo: Foo1128 = Foo1128.Foo Foo1127.foo

    let tryGetFoo (foo: Foo1128) : Foo1127 option =
        match foo with
        | Foo1128.Foo foo -> Some foo
        | Foo1128.Bar -> None
