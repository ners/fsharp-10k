namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo998 =
    | Foo of Foo997
    | Bar

[<RequireQualifiedAccess>]
module Foo998 =
    let foo: Foo998 = Foo998.Foo Foo997.foo

    let tryGetFoo (foo: Foo998) : Foo997 option =
        match foo with
        | Foo998.Foo foo -> Some foo
        | Foo998.Bar -> None
