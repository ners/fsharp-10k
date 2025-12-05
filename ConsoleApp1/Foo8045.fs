namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8045 =
    | Foo of Foo8044
    | Bar

[<RequireQualifiedAccess>]
module Foo8045 =
    let foo: Foo8045 = Foo8045.Foo Foo8044.foo

    let tryGetFoo (foo: Foo8045) : Foo8044 option =
        match foo with
        | Foo8045.Foo foo -> Some foo
        | Foo8045.Bar -> None
