namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8540 =
    | Foo of Foo8539
    | Bar

[<RequireQualifiedAccess>]
module Foo8540 =
    let foo: Foo8540 = Foo8540.Foo Foo8539.foo

    let tryGetFoo (foo: Foo8540) : Foo8539 option =
        match foo with
        | Foo8540.Foo foo -> Some foo
        | Foo8540.Bar -> None
