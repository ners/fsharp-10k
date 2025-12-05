namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8400 =
    | Foo of Foo8399
    | Bar

[<RequireQualifiedAccess>]
module Foo8400 =
    let foo: Foo8400 = Foo8400.Foo Foo8399.foo

    let tryGetFoo (foo: Foo8400) : Foo8399 option =
        match foo with
        | Foo8400.Foo foo -> Some foo
        | Foo8400.Bar -> None
