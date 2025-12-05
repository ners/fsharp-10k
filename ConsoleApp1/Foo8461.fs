namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8461 =
    | Foo of Foo8460
    | Bar

[<RequireQualifiedAccess>]
module Foo8461 =
    let foo: Foo8461 = Foo8461.Foo Foo8460.foo

    let tryGetFoo (foo: Foo8461) : Foo8460 option =
        match foo with
        | Foo8461.Foo foo -> Some foo
        | Foo8461.Bar -> None
