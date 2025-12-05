namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6425 =
    | Foo of Foo6424
    | Bar

[<RequireQualifiedAccess>]
module Foo6425 =
    let foo: Foo6425 = Foo6425.Foo Foo6424.foo

    let tryGetFoo (foo: Foo6425) : Foo6424 option =
        match foo with
        | Foo6425.Foo foo -> Some foo
        | Foo6425.Bar -> None
