namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9888 =
    | Foo of Foo9887
    | Bar

[<RequireQualifiedAccess>]
module Foo9888 =
    let foo: Foo9888 = Foo9888.Foo Foo9887.foo

    let tryGetFoo (foo: Foo9888) : Foo9887 option =
        match foo with
        | Foo9888.Foo foo -> Some foo
        | Foo9888.Bar -> None
