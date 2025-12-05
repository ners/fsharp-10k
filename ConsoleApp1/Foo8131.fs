namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8131 =
    | Foo of Foo8130
    | Bar

[<RequireQualifiedAccess>]
module Foo8131 =
    let foo: Foo8131 = Foo8131.Foo Foo8130.foo

    let tryGetFoo (foo: Foo8131) : Foo8130 option =
        match foo with
        | Foo8131.Foo foo -> Some foo
        | Foo8131.Bar -> None
