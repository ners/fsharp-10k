namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1882 =
    | Foo of Foo1881
    | Bar

[<RequireQualifiedAccess>]
module Foo1882 =
    let foo: Foo1882 = Foo1882.Foo Foo1881.foo

    let tryGetFoo (foo: Foo1882) : Foo1881 option =
        match foo with
        | Foo1882.Foo foo -> Some foo
        | Foo1882.Bar -> None
