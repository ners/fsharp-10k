namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2560 =
    | Foo of Foo2559
    | Bar

[<RequireQualifiedAccess>]
module Foo2560 =
    let foo: Foo2560 = Foo2560.Foo Foo2559.foo

    let tryGetFoo (foo: Foo2560) : Foo2559 option =
        match foo with
        | Foo2560.Foo foo -> Some foo
        | Foo2560.Bar -> None
