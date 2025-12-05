namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8439 =
    | Foo of Foo8438
    | Bar

[<RequireQualifiedAccess>]
module Foo8439 =
    let foo: Foo8439 = Foo8439.Foo Foo8438.foo

    let tryGetFoo (foo: Foo8439) : Foo8438 option =
        match foo with
        | Foo8439.Foo foo -> Some foo
        | Foo8439.Bar -> None
