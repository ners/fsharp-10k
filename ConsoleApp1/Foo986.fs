namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo986 =
    | Foo of Foo985
    | Bar

[<RequireQualifiedAccess>]
module Foo986 =
    let foo: Foo986 = Foo986.Foo Foo985.foo

    let tryGetFoo (foo: Foo986) : Foo985 option =
        match foo with
        | Foo986.Foo foo -> Some foo
        | Foo986.Bar -> None
