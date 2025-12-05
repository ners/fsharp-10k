namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2980 =
    | Foo of Foo2979
    | Bar

[<RequireQualifiedAccess>]
module Foo2980 =
    let foo: Foo2980 = Foo2980.Foo Foo2979.foo

    let tryGetFoo (foo: Foo2980) : Foo2979 option =
        match foo with
        | Foo2980.Foo foo -> Some foo
        | Foo2980.Bar -> None
