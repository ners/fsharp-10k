namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2607 =
    | Foo of Foo2606
    | Bar

[<RequireQualifiedAccess>]
module Foo2607 =
    let foo: Foo2607 = Foo2607.Foo Foo2606.foo

    let tryGetFoo (foo: Foo2607) : Foo2606 option =
        match foo with
        | Foo2607.Foo foo -> Some foo
        | Foo2607.Bar -> None
