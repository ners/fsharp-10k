namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2617 =
    | Foo of Foo2616
    | Bar

[<RequireQualifiedAccess>]
module Foo2617 =
    let foo: Foo2617 = Foo2617.Foo Foo2616.foo

    let tryGetFoo (foo: Foo2617) : Foo2616 option =
        match foo with
        | Foo2617.Foo foo -> Some foo
        | Foo2617.Bar -> None
