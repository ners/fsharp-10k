namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8140 =
    | Foo of Foo8139
    | Bar

[<RequireQualifiedAccess>]
module Foo8140 =
    let foo: Foo8140 = Foo8140.Foo Foo8139.foo

    let tryGetFoo (foo: Foo8140) : Foo8139 option =
        match foo with
        | Foo8140.Foo foo -> Some foo
        | Foo8140.Bar -> None
