namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2870 =
    | Foo of Foo2869
    | Bar

[<RequireQualifiedAccess>]
module Foo2870 =
    let foo: Foo2870 = Foo2870.Foo Foo2869.foo

    let tryGetFoo (foo: Foo2870) : Foo2869 option =
        match foo with
        | Foo2870.Foo foo -> Some foo
        | Foo2870.Bar -> None
