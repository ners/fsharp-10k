namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2882 =
    | Foo of Foo2881
    | Bar

[<RequireQualifiedAccess>]
module Foo2882 =
    let foo: Foo2882 = Foo2882.Foo Foo2881.foo

    let tryGetFoo (foo: Foo2882) : Foo2881 option =
        match foo with
        | Foo2882.Foo foo -> Some foo
        | Foo2882.Bar -> None
