namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2822 =
    | Foo of Foo2821
    | Bar

[<RequireQualifiedAccess>]
module Foo2822 =
    let foo: Foo2822 = Foo2822.Foo Foo2821.foo

    let tryGetFoo (foo: Foo2822) : Foo2821 option =
        match foo with
        | Foo2822.Foo foo -> Some foo
        | Foo2822.Bar -> None
