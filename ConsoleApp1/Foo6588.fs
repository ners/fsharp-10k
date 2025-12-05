namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6588 =
    | Foo of Foo6587
    | Bar

[<RequireQualifiedAccess>]
module Foo6588 =
    let foo: Foo6588 = Foo6588.Foo Foo6587.foo

    let tryGetFoo (foo: Foo6588) : Foo6587 option =
        match foo with
        | Foo6588.Foo foo -> Some foo
        | Foo6588.Bar -> None
