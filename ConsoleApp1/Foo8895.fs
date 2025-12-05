namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8895 =
    | Foo of Foo8894
    | Bar

[<RequireQualifiedAccess>]
module Foo8895 =
    let foo: Foo8895 = Foo8895.Foo Foo8894.foo

    let tryGetFoo (foo: Foo8895) : Foo8894 option =
        match foo with
        | Foo8895.Foo foo -> Some foo
        | Foo8895.Bar -> None
