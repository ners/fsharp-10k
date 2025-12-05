namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8377 =
    | Foo of Foo8376
    | Bar

[<RequireQualifiedAccess>]
module Foo8377 =
    let foo: Foo8377 = Foo8377.Foo Foo8376.foo

    let tryGetFoo (foo: Foo8377) : Foo8376 option =
        match foo with
        | Foo8377.Foo foo -> Some foo
        | Foo8377.Bar -> None
