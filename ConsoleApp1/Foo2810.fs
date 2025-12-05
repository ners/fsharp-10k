namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2810 =
    | Foo of Foo2809
    | Bar

[<RequireQualifiedAccess>]
module Foo2810 =
    let foo: Foo2810 = Foo2810.Foo Foo2809.foo

    let tryGetFoo (foo: Foo2810) : Foo2809 option =
        match foo with
        | Foo2810.Foo foo -> Some foo
        | Foo2810.Bar -> None
