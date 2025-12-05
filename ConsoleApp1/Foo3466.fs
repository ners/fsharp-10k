namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3466 =
    | Foo of Foo3465
    | Bar

[<RequireQualifiedAccess>]
module Foo3466 =
    let foo: Foo3466 = Foo3466.Foo Foo3465.foo

    let tryGetFoo (foo: Foo3466) : Foo3465 option =
        match foo with
        | Foo3466.Foo foo -> Some foo
        | Foo3466.Bar -> None
