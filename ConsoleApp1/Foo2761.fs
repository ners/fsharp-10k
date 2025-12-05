namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2761 =
    | Foo of Foo2760
    | Bar

[<RequireQualifiedAccess>]
module Foo2761 =
    let foo: Foo2761 = Foo2761.Foo Foo2760.foo

    let tryGetFoo (foo: Foo2761) : Foo2760 option =
        match foo with
        | Foo2761.Foo foo -> Some foo
        | Foo2761.Bar -> None
