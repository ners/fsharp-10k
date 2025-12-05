namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2053 =
    | Foo of Foo2052
    | Bar

[<RequireQualifiedAccess>]
module Foo2053 =
    let foo: Foo2053 = Foo2053.Foo Foo2052.foo

    let tryGetFoo (foo: Foo2053) : Foo2052 option =
        match foo with
        | Foo2053.Foo foo -> Some foo
        | Foo2053.Bar -> None
