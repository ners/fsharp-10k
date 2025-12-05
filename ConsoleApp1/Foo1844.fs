namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1844 =
    | Foo of Foo1843
    | Bar

[<RequireQualifiedAccess>]
module Foo1844 =
    let foo: Foo1844 = Foo1844.Foo Foo1843.foo

    let tryGetFoo (foo: Foo1844) : Foo1843 option =
        match foo with
        | Foo1844.Foo foo -> Some foo
        | Foo1844.Bar -> None
