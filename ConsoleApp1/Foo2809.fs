namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2809 =
    | Foo of Foo2808
    | Bar

[<RequireQualifiedAccess>]
module Foo2809 =
    let foo: Foo2809 = Foo2809.Foo Foo2808.foo

    let tryGetFoo (foo: Foo2809) : Foo2808 option =
        match foo with
        | Foo2809.Foo foo -> Some foo
        | Foo2809.Bar -> None
