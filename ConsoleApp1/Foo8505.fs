namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8505 =
    | Foo of Foo8504
    | Bar

[<RequireQualifiedAccess>]
module Foo8505 =
    let foo: Foo8505 = Foo8505.Foo Foo8504.foo

    let tryGetFoo (foo: Foo8505) : Foo8504 option =
        match foo with
        | Foo8505.Foo foo -> Some foo
        | Foo8505.Bar -> None
