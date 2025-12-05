namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8871 =
    | Foo of Foo8870
    | Bar

[<RequireQualifiedAccess>]
module Foo8871 =
    let foo: Foo8871 = Foo8871.Foo Foo8870.foo

    let tryGetFoo (foo: Foo8871) : Foo8870 option =
        match foo with
        | Foo8871.Foo foo -> Some foo
        | Foo8871.Bar -> None
