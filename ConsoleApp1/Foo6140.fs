namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6140 =
    | Foo of Foo6139
    | Bar

[<RequireQualifiedAccess>]
module Foo6140 =
    let foo: Foo6140 = Foo6140.Foo Foo6139.foo

    let tryGetFoo (foo: Foo6140) : Foo6139 option =
        match foo with
        | Foo6140.Foo foo -> Some foo
        | Foo6140.Bar -> None
