namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1897 =
    | Foo of Foo1896
    | Bar

[<RequireQualifiedAccess>]
module Foo1897 =
    let foo: Foo1897 = Foo1897.Foo Foo1896.foo

    let tryGetFoo (foo: Foo1897) : Foo1896 option =
        match foo with
        | Foo1897.Foo foo -> Some foo
        | Foo1897.Bar -> None
