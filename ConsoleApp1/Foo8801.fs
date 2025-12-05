namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8801 =
    | Foo of Foo8800
    | Bar

[<RequireQualifiedAccess>]
module Foo8801 =
    let foo: Foo8801 = Foo8801.Foo Foo8800.foo

    let tryGetFoo (foo: Foo8801) : Foo8800 option =
        match foo with
        | Foo8801.Foo foo -> Some foo
        | Foo8801.Bar -> None
