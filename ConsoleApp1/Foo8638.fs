namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8638 =
    | Foo of Foo8637
    | Bar

[<RequireQualifiedAccess>]
module Foo8638 =
    let foo: Foo8638 = Foo8638.Foo Foo8637.foo

    let tryGetFoo (foo: Foo8638) : Foo8637 option =
        match foo with
        | Foo8638.Foo foo -> Some foo
        | Foo8638.Bar -> None
