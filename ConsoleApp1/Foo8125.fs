namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8125 =
    | Foo of Foo8124
    | Bar

[<RequireQualifiedAccess>]
module Foo8125 =
    let foo: Foo8125 = Foo8125.Foo Foo8124.foo

    let tryGetFoo (foo: Foo8125) : Foo8124 option =
        match foo with
        | Foo8125.Foo foo -> Some foo
        | Foo8125.Bar -> None
