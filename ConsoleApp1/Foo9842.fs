namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9842 =
    | Foo of Foo9841
    | Bar

[<RequireQualifiedAccess>]
module Foo9842 =
    let foo: Foo9842 = Foo9842.Foo Foo9841.foo

    let tryGetFoo (foo: Foo9842) : Foo9841 option =
        match foo with
        | Foo9842.Foo foo -> Some foo
        | Foo9842.Bar -> None
