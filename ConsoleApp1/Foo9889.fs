namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9889 =
    | Foo of Foo9888
    | Bar

[<RequireQualifiedAccess>]
module Foo9889 =
    let foo: Foo9889 = Foo9889.Foo Foo9888.foo

    let tryGetFoo (foo: Foo9889) : Foo9888 option =
        match foo with
        | Foo9889.Foo foo -> Some foo
        | Foo9889.Bar -> None
