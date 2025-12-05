namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2919 =
    | Foo of Foo2918
    | Bar

[<RequireQualifiedAccess>]
module Foo2919 =
    let foo: Foo2919 = Foo2919.Foo Foo2918.foo

    let tryGetFoo (foo: Foo2919) : Foo2918 option =
        match foo with
        | Foo2919.Foo foo -> Some foo
        | Foo2919.Bar -> None
