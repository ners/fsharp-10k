namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2991 =
    | Foo of Foo2990
    | Bar

[<RequireQualifiedAccess>]
module Foo2991 =
    let foo: Foo2991 = Foo2991.Foo Foo2990.foo

    let tryGetFoo (foo: Foo2991) : Foo2990 option =
        match foo with
        | Foo2991.Foo foo -> Some foo
        | Foo2991.Bar -> None
