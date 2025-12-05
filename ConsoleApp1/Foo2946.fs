namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2946 =
    | Foo of Foo2945
    | Bar

[<RequireQualifiedAccess>]
module Foo2946 =
    let foo: Foo2946 = Foo2946.Foo Foo2945.foo

    let tryGetFoo (foo: Foo2946) : Foo2945 option =
        match foo with
        | Foo2946.Foo foo -> Some foo
        | Foo2946.Bar -> None
