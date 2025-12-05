namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8430 =
    | Foo of Foo8429
    | Bar

[<RequireQualifiedAccess>]
module Foo8430 =
    let foo: Foo8430 = Foo8430.Foo Foo8429.foo

    let tryGetFoo (foo: Foo8430) : Foo8429 option =
        match foo with
        | Foo8430.Foo foo -> Some foo
        | Foo8430.Bar -> None
