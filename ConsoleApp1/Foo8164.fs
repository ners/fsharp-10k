namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8164 =
    | Foo of Foo8163
    | Bar

[<RequireQualifiedAccess>]
module Foo8164 =
    let foo: Foo8164 = Foo8164.Foo Foo8163.foo

    let tryGetFoo (foo: Foo8164) : Foo8163 option =
        match foo with
        | Foo8164.Foo foo -> Some foo
        | Foo8164.Bar -> None
