namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6388 =
    | Foo of Foo6387
    | Bar

[<RequireQualifiedAccess>]
module Foo6388 =
    let foo: Foo6388 = Foo6388.Foo Foo6387.foo

    let tryGetFoo (foo: Foo6388) : Foo6387 option =
        match foo with
        | Foo6388.Foo foo -> Some foo
        | Foo6388.Bar -> None
