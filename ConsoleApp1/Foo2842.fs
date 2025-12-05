namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2842 =
    | Foo of Foo2841
    | Bar

[<RequireQualifiedAccess>]
module Foo2842 =
    let foo: Foo2842 = Foo2842.Foo Foo2841.foo

    let tryGetFoo (foo: Foo2842) : Foo2841 option =
        match foo with
        | Foo2842.Foo foo -> Some foo
        | Foo2842.Bar -> None
