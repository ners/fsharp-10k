namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo2972 =
    | Foo of Foo2971
    | Bar

[<RequireQualifiedAccess>]
module Foo2972 =
    let foo: Foo2972 = Foo2972.Foo Foo2971.foo

    let tryGetFoo (foo: Foo2972) : Foo2971 option =
        match foo with
        | Foo2972.Foo foo -> Some foo
        | Foo2972.Bar -> None
