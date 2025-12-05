namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2801 =
    | Foo of Foo2800
    | Bar

[<RequireQualifiedAccess>]
module Foo2801 =
    let foo: Foo2801 = Foo2801.Foo Foo2800.foo

    let tryGetFoo (foo: Foo2801) : Foo2800 option =
        match foo with
        | Foo2801.Foo foo -> Some foo
        | Foo2801.Bar -> None
