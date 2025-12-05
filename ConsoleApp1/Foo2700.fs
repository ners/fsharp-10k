namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2700 =
    | Foo of Foo2699
    | Bar

[<RequireQualifiedAccess>]
module Foo2700 =
    let foo: Foo2700 = Foo2700.Foo Foo2699.foo

    let tryGetFoo (foo: Foo2700) : Foo2699 option =
        match foo with
        | Foo2700.Foo foo -> Some foo
        | Foo2700.Bar -> None
