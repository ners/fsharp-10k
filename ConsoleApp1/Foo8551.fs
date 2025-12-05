namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8551 =
    | Foo of Foo8550
    | Bar

[<RequireQualifiedAccess>]
module Foo8551 =
    let foo: Foo8551 = Foo8551.Foo Foo8550.foo

    let tryGetFoo (foo: Foo8551) : Foo8550 option =
        match foo with
        | Foo8551.Foo foo -> Some foo
        | Foo8551.Bar -> None
