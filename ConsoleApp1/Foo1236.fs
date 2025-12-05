namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1236 =
    | Foo of Foo1235
    | Bar

[<RequireQualifiedAccess>]
module Foo1236 =
    let foo: Foo1236 = Foo1236.Foo Foo1235.foo

    let tryGetFoo (foo: Foo1236) : Foo1235 option =
        match foo with
        | Foo1236.Foo foo -> Some foo
        | Foo1236.Bar -> None
