namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2676 =
    | Foo of Foo2675
    | Bar

[<RequireQualifiedAccess>]
module Foo2676 =
    let foo: Foo2676 = Foo2676.Foo Foo2675.foo

    let tryGetFoo (foo: Foo2676) : Foo2675 option =
        match foo with
        | Foo2676.Foo foo -> Some foo
        | Foo2676.Bar -> None
