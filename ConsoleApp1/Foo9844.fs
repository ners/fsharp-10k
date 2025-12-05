namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9844 =
    | Foo of Foo9843
    | Bar

[<RequireQualifiedAccess>]
module Foo9844 =
    let foo: Foo9844 = Foo9844.Foo Foo9843.foo

    let tryGetFoo (foo: Foo9844) : Foo9843 option =
        match foo with
        | Foo9844.Foo foo -> Some foo
        | Foo9844.Bar -> None
