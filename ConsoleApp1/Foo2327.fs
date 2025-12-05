namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2327 =
    | Foo of Foo2326
    | Bar

[<RequireQualifiedAccess>]
module Foo2327 =
    let foo: Foo2327 = Foo2327.Foo Foo2326.foo

    let tryGetFoo (foo: Foo2327) : Foo2326 option =
        match foo with
        | Foo2327.Foo foo -> Some foo
        | Foo2327.Bar -> None
