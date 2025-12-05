namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2296 =
    | Foo of Foo2295
    | Bar

[<RequireQualifiedAccess>]
module Foo2296 =
    let foo: Foo2296 = Foo2296.Foo Foo2295.foo

    let tryGetFoo (foo: Foo2296) : Foo2295 option =
        match foo with
        | Foo2296.Foo foo -> Some foo
        | Foo2296.Bar -> None
