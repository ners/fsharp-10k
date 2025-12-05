namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8768 =
    | Foo of Foo8767
    | Bar

[<RequireQualifiedAccess>]
module Foo8768 =
    let foo: Foo8768 = Foo8768.Foo Foo8767.foo

    let tryGetFoo (foo: Foo8768) : Foo8767 option =
        match foo with
        | Foo8768.Foo foo -> Some foo
        | Foo8768.Bar -> None
