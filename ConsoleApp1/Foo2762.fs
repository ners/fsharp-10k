namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2762 =
    | Foo of Foo2761
    | Bar

[<RequireQualifiedAccess>]
module Foo2762 =
    let foo: Foo2762 = Foo2762.Foo Foo2761.foo

    let tryGetFoo (foo: Foo2762) : Foo2761 option =
        match foo with
        | Foo2762.Foo foo -> Some foo
        | Foo2762.Bar -> None
