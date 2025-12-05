namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo1400 =
    | Foo of Foo1399
    | Bar

[<RequireQualifiedAccess>]
module Foo1400 =
    let foo: Foo1400 = Foo1400.Foo Foo1399.foo

    let tryGetFoo (foo: Foo1400) : Foo1399 option =
        match foo with
        | Foo1400.Foo foo -> Some foo
        | Foo1400.Bar -> None
