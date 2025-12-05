namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8302 =
    | Foo of Foo8301
    | Bar

[<RequireQualifiedAccess>]
module Foo8302 =
    let foo: Foo8302 = Foo8302.Foo Foo8301.foo

    let tryGetFoo (foo: Foo8302) : Foo8301 option =
        match foo with
        | Foo8302.Foo foo -> Some foo
        | Foo8302.Bar -> None
