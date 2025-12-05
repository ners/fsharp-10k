namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo4041 =
    | Foo of Foo4040
    | Bar

[<RequireQualifiedAccess>]
module Foo4041 =
    let foo: Foo4041 = Foo4041.Foo Foo4040.foo

    let tryGetFoo (foo: Foo4041) : Foo4040 option =
        match foo with
        | Foo4041.Foo foo -> Some foo
        | Foo4041.Bar -> None
