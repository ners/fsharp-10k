namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6626 =
    | Foo of Foo6625
    | Bar

[<RequireQualifiedAccess>]
module Foo6626 =
    let foo: Foo6626 = Foo6626.Foo Foo6625.foo

    let tryGetFoo (foo: Foo6626) : Foo6625 option =
        match foo with
        | Foo6626.Foo foo -> Some foo
        | Foo6626.Bar -> None
