namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8033 =
    | Foo of Foo8032
    | Bar

[<RequireQualifiedAccess>]
module Foo8033 =
    let foo: Foo8033 = Foo8033.Foo Foo8032.foo

    let tryGetFoo (foo: Foo8033) : Foo8032 option =
        match foo with
        | Foo8033.Foo foo -> Some foo
        | Foo8033.Bar -> None
