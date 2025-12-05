namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo164 =
    | Foo of Foo163
    | Bar

[<RequireQualifiedAccess>]
module Foo164 =
    let foo: Foo164 = Foo164.Foo Foo163.foo

    let tryGetFoo (foo: Foo164) : Foo163 option =
        match foo with
        | Foo164.Foo foo -> Some foo
        | Foo164.Bar -> None
