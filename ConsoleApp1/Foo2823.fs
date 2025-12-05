namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2823 =
    | Foo of Foo2822
    | Bar

[<RequireQualifiedAccess>]
module Foo2823 =
    let foo: Foo2823 = Foo2823.Foo Foo2822.foo

    let tryGetFoo (foo: Foo2823) : Foo2822 option =
        match foo with
        | Foo2823.Foo foo -> Some foo
        | Foo2823.Bar -> None
