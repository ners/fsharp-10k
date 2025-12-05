namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1588 =
    | Foo of Foo1587
    | Bar

[<RequireQualifiedAccess>]
module Foo1588 =
    let foo: Foo1588 = Foo1588.Foo Foo1587.foo

    let tryGetFoo (foo: Foo1588) : Foo1587 option =
        match foo with
        | Foo1588.Foo foo -> Some foo
        | Foo1588.Bar -> None
