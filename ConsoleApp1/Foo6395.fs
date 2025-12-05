namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6395 =
    | Foo of Foo6394
    | Bar

[<RequireQualifiedAccess>]
module Foo6395 =
    let foo: Foo6395 = Foo6395.Foo Foo6394.foo

    let tryGetFoo (foo: Foo6395) : Foo6394 option =
        match foo with
        | Foo6395.Foo foo -> Some foo
        | Foo6395.Bar -> None
