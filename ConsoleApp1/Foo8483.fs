namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8483 =
    | Foo of Foo8482
    | Bar

[<RequireQualifiedAccess>]
module Foo8483 =
    let foo: Foo8483 = Foo8483.Foo Foo8482.foo

    let tryGetFoo (foo: Foo8483) : Foo8482 option =
        match foo with
        | Foo8483.Foo foo -> Some foo
        | Foo8483.Bar -> None
