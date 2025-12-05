namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9843 =
    | Foo of Foo9842
    | Bar

[<RequireQualifiedAccess>]
module Foo9843 =
    let foo: Foo9843 = Foo9843.Foo Foo9842.foo

    let tryGetFoo (foo: Foo9843) : Foo9842 option =
        match foo with
        | Foo9843.Foo foo -> Some foo
        | Foo9843.Bar -> None
