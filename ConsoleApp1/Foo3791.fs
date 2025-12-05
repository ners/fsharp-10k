namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3791 =
    | Foo of Foo3790
    | Bar

[<RequireQualifiedAccess>]
module Foo3791 =
    let foo: Foo3791 = Foo3791.Foo Foo3790.foo

    let tryGetFoo (foo: Foo3791) : Foo3790 option =
        match foo with
        | Foo3791.Foo foo -> Some foo
        | Foo3791.Bar -> None
