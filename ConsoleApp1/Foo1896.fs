namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1896 =
    | Foo of Foo1895
    | Bar

[<RequireQualifiedAccess>]
module Foo1896 =
    let foo: Foo1896 = Foo1896.Foo Foo1895.foo

    let tryGetFoo (foo: Foo1896) : Foo1895 option =
        match foo with
        | Foo1896.Foo foo -> Some foo
        | Foo1896.Bar -> None
