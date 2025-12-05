namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6791 =
    | Foo of Foo6790
    | Bar

[<RequireQualifiedAccess>]
module Foo6791 =
    let foo: Foo6791 = Foo6791.Foo Foo6790.foo

    let tryGetFoo (foo: Foo6791) : Foo6790 option =
        match foo with
        | Foo6791.Foo foo -> Some foo
        | Foo6791.Bar -> None
