namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo907 =
    | Foo of Foo906
    | Bar

[<RequireQualifiedAccess>]
module Foo907 =
    let foo: Foo907 = Foo907.Foo Foo906.foo

    let tryGetFoo (foo: Foo907) : Foo906 option =
        match foo with
        | Foo907.Foo foo -> Some foo
        | Foo907.Bar -> None
