namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2583 =
    | Foo of Foo2582
    | Bar

[<RequireQualifiedAccess>]
module Foo2583 =
    let foo: Foo2583 = Foo2583.Foo Foo2582.foo

    let tryGetFoo (foo: Foo2583) : Foo2582 option =
        match foo with
        | Foo2583.Foo foo -> Some foo
        | Foo2583.Bar -> None
