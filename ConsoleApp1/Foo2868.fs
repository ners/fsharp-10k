namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2868 =
    | Foo of Foo2867
    | Bar

[<RequireQualifiedAccess>]
module Foo2868 =
    let foo: Foo2868 = Foo2868.Foo Foo2867.foo

    let tryGetFoo (foo: Foo2868) : Foo2867 option =
        match foo with
        | Foo2868.Foo foo -> Some foo
        | Foo2868.Bar -> None
