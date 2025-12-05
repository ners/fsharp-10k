namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8333 =
    | Foo of Foo8332
    | Bar

[<RequireQualifiedAccess>]
module Foo8333 =
    let foo: Foo8333 = Foo8333.Foo Foo8332.foo

    let tryGetFoo (foo: Foo8333) : Foo8332 option =
        match foo with
        | Foo8333.Foo foo -> Some foo
        | Foo8333.Bar -> None
