namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3199 =
    | Foo of Foo3198
    | Bar

[<RequireQualifiedAccess>]
module Foo3199 =
    let foo: Foo3199 = Foo3199.Foo Foo3198.foo

    let tryGetFoo (foo: Foo3199) : Foo3198 option =
        match foo with
        | Foo3199.Foo foo -> Some foo
        | Foo3199.Bar -> None
