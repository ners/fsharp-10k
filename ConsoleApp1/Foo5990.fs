namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo5990 =
    | Foo of Foo5989
    | Bar

[<RequireQualifiedAccess>]
module Foo5990 =
    let foo: Foo5990 = Foo5990.Foo Foo5989.foo

    let tryGetFoo (foo: Foo5990) : Foo5989 option =
        match foo with
        | Foo5990.Foo foo -> Some foo
        | Foo5990.Bar -> None
