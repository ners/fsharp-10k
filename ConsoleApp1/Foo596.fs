namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo596 =
    | Foo of Foo595
    | Bar

[<RequireQualifiedAccess>]
module Foo596 =
    let foo: Foo596 = Foo596.Foo Foo595.foo

    let tryGetFoo (foo: Foo596) : Foo595 option =
        match foo with
        | Foo596.Foo foo -> Some foo
        | Foo596.Bar -> None
