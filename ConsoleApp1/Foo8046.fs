namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8046 =
    | Foo of Foo8045
    | Bar

[<RequireQualifiedAccess>]
module Foo8046 =
    let foo: Foo8046 = Foo8046.Foo Foo8045.foo

    let tryGetFoo (foo: Foo8046) : Foo8045 option =
        match foo with
        | Foo8046.Foo foo -> Some foo
        | Foo8046.Bar -> None
