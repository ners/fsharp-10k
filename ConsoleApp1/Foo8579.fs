namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8579 =
    | Foo of Foo8578
    | Bar

[<RequireQualifiedAccess>]
module Foo8579 =
    let foo: Foo8579 = Foo8579.Foo Foo8578.foo

    let tryGetFoo (foo: Foo8579) : Foo8578 option =
        match foo with
        | Foo8579.Foo foo -> Some foo
        | Foo8579.Bar -> None
