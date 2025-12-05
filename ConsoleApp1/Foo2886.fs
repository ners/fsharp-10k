namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2886 =
    | Foo of Foo2885
    | Bar

[<RequireQualifiedAccess>]
module Foo2886 =
    let foo: Foo2886 = Foo2886.Foo Foo2885.foo

    let tryGetFoo (foo: Foo2886) : Foo2885 option =
        match foo with
        | Foo2886.Foo foo -> Some foo
        | Foo2886.Bar -> None
