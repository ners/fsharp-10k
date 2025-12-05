namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo9764 =
    | Foo of Foo9763
    | Bar

[<RequireQualifiedAccess>]
module Foo9764 =
    let foo: Foo9764 = Foo9764.Foo Foo9763.foo

    let tryGetFoo (foo: Foo9764) : Foo9763 option =
        match foo with
        | Foo9764.Foo foo -> Some foo
        | Foo9764.Bar -> None
