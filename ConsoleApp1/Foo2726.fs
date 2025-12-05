namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2726 =
    | Foo of Foo2725
    | Bar

[<RequireQualifiedAccess>]
module Foo2726 =
    let foo: Foo2726 = Foo2726.Foo Foo2725.foo

    let tryGetFoo (foo: Foo2726) : Foo2725 option =
        match foo with
        | Foo2726.Foo foo -> Some foo
        | Foo2726.Bar -> None
