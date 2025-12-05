namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2716 =
    | Foo of Foo2715
    | Bar

[<RequireQualifiedAccess>]
module Foo2716 =
    let foo: Foo2716 = Foo2716.Foo Foo2715.foo

    let tryGetFoo (foo: Foo2716) : Foo2715 option =
        match foo with
        | Foo2716.Foo foo -> Some foo
        | Foo2716.Bar -> None
