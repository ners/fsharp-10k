namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo999 =
    | Foo of Foo998
    | Bar

[<RequireQualifiedAccess>]
module Foo999 =
    let foo: Foo999 = Foo999.Foo Foo998.foo

    let tryGetFoo (foo: Foo999) : Foo998 option =
        match foo with
        | Foo999.Foo foo -> Some foo
        | Foo999.Bar -> None
