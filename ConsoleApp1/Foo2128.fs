namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2128 =
    | Foo of Foo2127
    | Bar

[<RequireQualifiedAccess>]
module Foo2128 =
    let foo: Foo2128 = Foo2128.Foo Foo2127.foo

    let tryGetFoo (foo: Foo2128) : Foo2127 option =
        match foo with
        | Foo2128.Foo foo -> Some foo
        | Foo2128.Bar -> None
