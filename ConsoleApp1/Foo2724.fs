namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2724 =
    | Foo of Foo2723
    | Bar

[<RequireQualifiedAccess>]
module Foo2724 =
    let foo: Foo2724 = Foo2724.Foo Foo2723.foo

    let tryGetFoo (foo: Foo2724) : Foo2723 option =
        match foo with
        | Foo2724.Foo foo -> Some foo
        | Foo2724.Bar -> None
