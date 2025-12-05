namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9897 =
    | Foo of Foo9896
    | Bar

[<RequireQualifiedAccess>]
module Foo9897 =
    let foo: Foo9897 = Foo9897.Foo Foo9896.foo

    let tryGetFoo (foo: Foo9897) : Foo9896 option =
        match foo with
        | Foo9897.Foo foo -> Some foo
        | Foo9897.Bar -> None
