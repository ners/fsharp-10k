namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3792 =
    | Foo of Foo3791
    | Bar

[<RequireQualifiedAccess>]
module Foo3792 =
    let foo: Foo3792 = Foo3792.Foo Foo3791.foo

    let tryGetFoo (foo: Foo3792) : Foo3791 option =
        match foo with
        | Foo3792.Foo foo -> Some foo
        | Foo3792.Bar -> None
