namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2743 =
    | Foo of Foo2742
    | Bar

[<RequireQualifiedAccess>]
module Foo2743 =
    let foo: Foo2743 = Foo2743.Foo Foo2742.foo

    let tryGetFoo (foo: Foo2743) : Foo2742 option =
        match foo with
        | Foo2743.Foo foo -> Some foo
        | Foo2743.Bar -> None
