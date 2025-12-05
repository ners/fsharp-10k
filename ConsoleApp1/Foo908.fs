namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo908 =
    | Foo of Foo907
    | Bar

[<RequireQualifiedAccess>]
module Foo908 =
    let foo: Foo908 = Foo908.Foo Foo907.foo

    let tryGetFoo (foo: Foo908) : Foo907 option =
        match foo with
        | Foo908.Foo foo -> Some foo
        | Foo908.Bar -> None
