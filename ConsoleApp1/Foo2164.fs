namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2164 =
    | Foo of Foo2163
    | Bar

[<RequireQualifiedAccess>]
module Foo2164 =
    let foo: Foo2164 = Foo2164.Foo Foo2163.foo

    let tryGetFoo (foo: Foo2164) : Foo2163 option =
        match foo with
        | Foo2164.Foo foo -> Some foo
        | Foo2164.Bar -> None
