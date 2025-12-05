namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2889 =
    | Foo of Foo2888
    | Bar

[<RequireQualifiedAccess>]
module Foo2889 =
    let foo: Foo2889 = Foo2889.Foo Foo2888.foo

    let tryGetFoo (foo: Foo2889) : Foo2888 option =
        match foo with
        | Foo2889.Foo foo -> Some foo
        | Foo2889.Bar -> None
