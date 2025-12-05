namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8504 =
    | Foo of Foo8503
    | Bar

[<RequireQualifiedAccess>]
module Foo8504 =
    let foo: Foo8504 = Foo8504.Foo Foo8503.foo

    let tryGetFoo (foo: Foo8504) : Foo8503 option =
        match foo with
        | Foo8504.Foo foo -> Some foo
        | Foo8504.Bar -> None
