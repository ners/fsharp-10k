namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo495 =
    | Foo of Foo494
    | Bar

[<RequireQualifiedAccess>]
module Foo495 =
    let foo: Foo495 = Foo495.Foo Foo494.foo

    let tryGetFoo (foo: Foo495) : Foo494 option =
        match foo with
        | Foo495.Foo foo -> Some foo
        | Foo495.Bar -> None
