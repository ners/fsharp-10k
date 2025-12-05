namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6067 =
    | Foo of Foo6066
    | Bar

[<RequireQualifiedAccess>]
module Foo6067 =
    let foo: Foo6067 = Foo6067.Foo Foo6066.foo

    let tryGetFoo (foo: Foo6067) : Foo6066 option =
        match foo with
        | Foo6067.Foo foo -> Some foo
        | Foo6067.Bar -> None
