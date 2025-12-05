namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2701 =
    | Foo of Foo2700
    | Bar

[<RequireQualifiedAccess>]
module Foo2701 =
    let foo: Foo2701 = Foo2701.Foo Foo2700.foo

    let tryGetFoo (foo: Foo2701) : Foo2700 option =
        match foo with
        | Foo2701.Foo foo -> Some foo
        | Foo2701.Bar -> None
