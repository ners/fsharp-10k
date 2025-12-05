namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2783 =
    | Foo of Foo2782
    | Bar

[<RequireQualifiedAccess>]
module Foo2783 =
    let foo: Foo2783 = Foo2783.Foo Foo2782.foo

    let tryGetFoo (foo: Foo2783) : Foo2782 option =
        match foo with
        | Foo2783.Foo foo -> Some foo
        | Foo2783.Bar -> None
