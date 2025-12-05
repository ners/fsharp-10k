namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8051 =
    | Foo of Foo8050
    | Bar

[<RequireQualifiedAccess>]
module Foo8051 =
    let foo: Foo8051 = Foo8051.Foo Foo8050.foo

    let tryGetFoo (foo: Foo8051) : Foo8050 option =
        match foo with
        | Foo8051.Foo foo -> Some foo
        | Foo8051.Bar -> None
