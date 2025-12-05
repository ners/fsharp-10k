namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8649 =
    | Foo of Foo8648
    | Bar

[<RequireQualifiedAccess>]
module Foo8649 =
    let foo: Foo8649 = Foo8649.Foo Foo8648.foo

    let tryGetFoo (foo: Foo8649) : Foo8648 option =
        match foo with
        | Foo8649.Foo foo -> Some foo
        | Foo8649.Bar -> None
