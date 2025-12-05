namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8531 =
    | Foo of Foo8530
    | Bar

[<RequireQualifiedAccess>]
module Foo8531 =
    let foo: Foo8531 = Foo8531.Foo Foo8530.foo

    let tryGetFoo (foo: Foo8531) : Foo8530 option =
        match foo with
        | Foo8531.Foo foo -> Some foo
        | Foo8531.Bar -> None
