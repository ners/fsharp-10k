namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2040 =
    | Foo of Foo2039
    | Bar

[<RequireQualifiedAccess>]
module Foo2040 =
    let foo: Foo2040 = Foo2040.Foo Foo2039.foo

    let tryGetFoo (foo: Foo2040) : Foo2039 option =
        match foo with
        | Foo2040.Foo foo -> Some foo
        | Foo2040.Bar -> None
