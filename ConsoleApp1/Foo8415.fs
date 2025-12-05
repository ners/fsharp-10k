namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8415 =
    | Foo of Foo8414
    | Bar

[<RequireQualifiedAccess>]
module Foo8415 =
    let foo: Foo8415 = Foo8415.Foo Foo8414.foo

    let tryGetFoo (foo: Foo8415) : Foo8414 option =
        match foo with
        | Foo8415.Foo foo -> Some foo
        | Foo8415.Bar -> None
