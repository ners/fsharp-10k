namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8800 =
    | Foo of Foo8799
    | Bar

[<RequireQualifiedAccess>]
module Foo8800 =
    let foo: Foo8800 = Foo8800.Foo Foo8799.foo

    let tryGetFoo (foo: Foo8800) : Foo8799 option =
        match foo with
        | Foo8800.Foo foo -> Some foo
        | Foo8800.Bar -> None
