namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8558 =
    | Foo of Foo8557
    | Bar

[<RequireQualifiedAccess>]
module Foo8558 =
    let foo: Foo8558 = Foo8558.Foo Foo8557.foo

    let tryGetFoo (foo: Foo8558) : Foo8557 option =
        match foo with
        | Foo8558.Foo foo -> Some foo
        | Foo8558.Bar -> None
