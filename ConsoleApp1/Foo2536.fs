namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2536 =
    | Foo of Foo2535
    | Bar

[<RequireQualifiedAccess>]
module Foo2536 =
    let foo: Foo2536 = Foo2536.Foo Foo2535.foo

    let tryGetFoo (foo: Foo2536) : Foo2535 option =
        match foo with
        | Foo2536.Foo foo -> Some foo
        | Foo2536.Bar -> None
