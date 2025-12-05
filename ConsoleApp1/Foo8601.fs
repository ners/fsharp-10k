namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8601 =
    | Foo of Foo8600
    | Bar

[<RequireQualifiedAccess>]
module Foo8601 =
    let foo: Foo8601 = Foo8601.Foo Foo8600.foo

    let tryGetFoo (foo: Foo8601) : Foo8600 option =
        match foo with
        | Foo8601.Foo foo -> Some foo
        | Foo8601.Bar -> None
