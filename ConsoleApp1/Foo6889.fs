namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6889 =
    | Foo of Foo6888
    | Bar

[<RequireQualifiedAccess>]
module Foo6889 =
    let foo: Foo6889 = Foo6889.Foo Foo6888.foo

    let tryGetFoo (foo: Foo6889) : Foo6888 option =
        match foo with
        | Foo6889.Foo foo -> Some foo
        | Foo6889.Bar -> None
