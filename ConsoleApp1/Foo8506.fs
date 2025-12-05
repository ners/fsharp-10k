namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8506 =
    | Foo of Foo8505
    | Bar

[<RequireQualifiedAccess>]
module Foo8506 =
    let foo: Foo8506 = Foo8506.Foo Foo8505.foo

    let tryGetFoo (foo: Foo8506) : Foo8505 option =
        match foo with
        | Foo8506.Foo foo -> Some foo
        | Foo8506.Bar -> None
