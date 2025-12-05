namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8146 =
    | Foo of Foo8145
    | Bar

[<RequireQualifiedAccess>]
module Foo8146 =
    let foo: Foo8146 = Foo8146.Foo Foo8145.foo

    let tryGetFoo (foo: Foo8146) : Foo8145 option =
        match foo with
        | Foo8146.Foo foo -> Some foo
        | Foo8146.Bar -> None
