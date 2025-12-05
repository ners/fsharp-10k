namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8071 =
    | Foo of Foo8070
    | Bar

[<RequireQualifiedAccess>]
module Foo8071 =
    let foo: Foo8071 = Foo8071.Foo Foo8070.foo

    let tryGetFoo (foo: Foo8071) : Foo8070 option =
        match foo with
        | Foo8071.Foo foo -> Some foo
        | Foo8071.Bar -> None
