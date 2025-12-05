namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6231 =
    | Foo of Foo6230
    | Bar

[<RequireQualifiedAccess>]
module Foo6231 =
    let foo: Foo6231 = Foo6231.Foo Foo6230.foo

    let tryGetFoo (foo: Foo6231) : Foo6230 option =
        match foo with
        | Foo6231.Foo foo -> Some foo
        | Foo6231.Bar -> None
