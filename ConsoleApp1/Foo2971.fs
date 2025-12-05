namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2971 =
    | Foo of Foo2970
    | Bar

[<RequireQualifiedAccess>]
module Foo2971 =
    let foo: Foo2971 = Foo2971.Foo Foo2970.foo

    let tryGetFoo (foo: Foo2971) : Foo2970 option =
        match foo with
        | Foo2971.Foo foo -> Some foo
        | Foo2971.Bar -> None
