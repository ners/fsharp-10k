namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2863 =
    | Foo of Foo2862
    | Bar

[<RequireQualifiedAccess>]
module Foo2863 =
    let foo: Foo2863 = Foo2863.Foo Foo2862.foo

    let tryGetFoo (foo: Foo2863) : Foo2862 option =
        match foo with
        | Foo2863.Foo foo -> Some foo
        | Foo2863.Bar -> None
