namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8578 =
    | Foo of Foo8577
    | Bar

[<RequireQualifiedAccess>]
module Foo8578 =
    let foo: Foo8578 = Foo8578.Foo Foo8577.foo

    let tryGetFoo (foo: Foo8578) : Foo8577 option =
        match foo with
        | Foo8578.Foo foo -> Some foo
        | Foo8578.Bar -> None
