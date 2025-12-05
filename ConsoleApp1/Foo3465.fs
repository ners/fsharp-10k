namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3465 =
    | Foo of Foo3464
    | Bar

[<RequireQualifiedAccess>]
module Foo3465 =
    let foo: Foo3465 = Foo3465.Foo Foo3464.foo

    let tryGetFoo (foo: Foo3465) : Foo3464 option =
        match foo with
        | Foo3465.Foo foo -> Some foo
        | Foo3465.Bar -> None
