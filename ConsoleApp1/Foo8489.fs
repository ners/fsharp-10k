namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8489 =
    | Foo of Foo8488
    | Bar

[<RequireQualifiedAccess>]
module Foo8489 =
    let foo: Foo8489 = Foo8489.Foo Foo8488.foo

    let tryGetFoo (foo: Foo8489) : Foo8488 option =
        match foo with
        | Foo8489.Foo foo -> Some foo
        | Foo8489.Bar -> None
