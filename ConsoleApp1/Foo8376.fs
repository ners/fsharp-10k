namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8376 =
    | Foo of Foo8375
    | Bar

[<RequireQualifiedAccess>]
module Foo8376 =
    let foo: Foo8376 = Foo8376.Foo Foo8375.foo

    let tryGetFoo (foo: Foo8376) : Foo8375 option =
        match foo with
        | Foo8376.Foo foo -> Some foo
        | Foo8376.Bar -> None
