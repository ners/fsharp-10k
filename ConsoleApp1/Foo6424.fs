namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6424 =
    | Foo of Foo6423
    | Bar

[<RequireQualifiedAccess>]
module Foo6424 =
    let foo: Foo6424 = Foo6424.Foo Foo6423.foo

    let tryGetFoo (foo: Foo6424) : Foo6423 option =
        match foo with
        | Foo6424.Foo foo -> Some foo
        | Foo6424.Bar -> None
