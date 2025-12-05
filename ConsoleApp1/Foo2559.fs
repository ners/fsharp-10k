namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2559 =
    | Foo of Foo2558
    | Bar

[<RequireQualifiedAccess>]
module Foo2559 =
    let foo: Foo2559 = Foo2559.Foo Foo2558.foo

    let tryGetFoo (foo: Foo2559) : Foo2558 option =
        match foo with
        | Foo2559.Foo foo -> Some foo
        | Foo2559.Bar -> None
