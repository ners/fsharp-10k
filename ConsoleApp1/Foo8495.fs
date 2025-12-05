namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8495 =
    | Foo of Foo8494
    | Bar

[<RequireQualifiedAccess>]
module Foo8495 =
    let foo: Foo8495 = Foo8495.Foo Foo8494.foo

    let tryGetFoo (foo: Foo8495) : Foo8494 option =
        match foo with
        | Foo8495.Foo foo -> Some foo
        | Foo8495.Bar -> None
