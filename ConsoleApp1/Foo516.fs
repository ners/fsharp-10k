namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo516 =
    | Foo of Foo515
    | Bar

[<RequireQualifiedAccess>]
module Foo516 =
    let foo: Foo516 = Foo516.Foo Foo515.foo

    let tryGetFoo (foo: Foo516) : Foo515 option =
        match foo with
        | Foo516.Foo foo -> Some foo
        | Foo516.Bar -> None
