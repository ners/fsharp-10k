namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo8446 =
    | Foo of Foo8445
    | Bar

[<RequireQualifiedAccess>]
module Foo8446 =
    let foo: Foo8446 = Foo8446.Foo Foo8445.foo

    let tryGetFoo (foo: Foo8446) : Foo8445 option =
        match foo with
        | Foo8446.Foo foo -> Some foo
        | Foo8446.Bar -> None
