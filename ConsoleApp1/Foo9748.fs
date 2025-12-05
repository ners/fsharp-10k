namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9748 =
    | Foo of Foo9747
    | Bar

[<RequireQualifiedAccess>]
module Foo9748 =
    let foo: Foo9748 = Foo9748.Foo Foo9747.foo

    let tryGetFoo (foo: Foo9748) : Foo9747 option =
        match foo with
        | Foo9748.Foo foo -> Some foo
        | Foo9748.Bar -> None
