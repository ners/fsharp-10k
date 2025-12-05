namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo6465 =
    | Foo of Foo6464
    | Bar

[<RequireQualifiedAccess>]
module Foo6465 =
    let foo: Foo6465 = Foo6465.Foo Foo6464.foo

    let tryGetFoo (foo: Foo6465) : Foo6464 option =
        match foo with
        | Foo6465.Foo foo -> Some foo
        | Foo6465.Bar -> None
