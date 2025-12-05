namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9845 =
    | Foo of Foo9844
    | Bar

[<RequireQualifiedAccess>]
module Foo9845 =
    let foo: Foo9845 = Foo9845.Foo Foo9844.foo

    let tryGetFoo (foo: Foo9845) : Foo9844 option =
        match foo with
        | Foo9845.Foo foo -> Some foo
        | Foo9845.Bar -> None
