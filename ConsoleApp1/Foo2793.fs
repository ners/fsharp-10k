namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2793 =
    | Foo of Foo2792
    | Bar

[<RequireQualifiedAccess>]
module Foo2793 =
    let foo: Foo2793 = Foo2793.Foo Foo2792.foo

    let tryGetFoo (foo: Foo2793) : Foo2792 option =
        match foo with
        | Foo2793.Foo foo -> Some foo
        | Foo2793.Bar -> None
