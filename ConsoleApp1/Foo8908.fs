namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8908 =
    | Foo of Foo8907
    | Bar

[<RequireQualifiedAccess>]
module Foo8908 =
    let foo: Foo8908 = Foo8908.Foo Foo8907.foo

    let tryGetFoo (foo: Foo8908) : Foo8907 option =
        match foo with
        | Foo8908.Foo foo -> Some foo
        | Foo8908.Bar -> None
