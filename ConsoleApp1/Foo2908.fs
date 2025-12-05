namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2908 =
    | Foo of Foo2907
    | Bar

[<RequireQualifiedAccess>]
module Foo2908 =
    let foo: Foo2908 = Foo2908.Foo Foo2907.foo

    let tryGetFoo (foo: Foo2908) : Foo2907 option =
        match foo with
        | Foo2908.Foo foo -> Some foo
        | Foo2908.Bar -> None
