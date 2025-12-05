namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3927 =
    | Foo of Foo3926
    | Bar

[<RequireQualifiedAccess>]
module Foo3927 =
    let foo: Foo3927 = Foo3927.Foo Foo3926.foo

    let tryGetFoo (foo: Foo3927) : Foo3926 option =
        match foo with
        | Foo3927.Foo foo -> Some foo
        | Foo3927.Bar -> None
