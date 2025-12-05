namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2677 =
    | Foo of Foo2676
    | Bar

[<RequireQualifiedAccess>]
module Foo2677 =
    let foo: Foo2677 = Foo2677.Foo Foo2676.foo

    let tryGetFoo (foo: Foo2677) : Foo2676 option =
        match foo with
        | Foo2677.Foo foo -> Some foo
        | Foo2677.Bar -> None
