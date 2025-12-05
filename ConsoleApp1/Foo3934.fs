namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3934 =
    | Foo of Foo3933
    | Bar

[<RequireQualifiedAccess>]
module Foo3934 =
    let foo: Foo3934 = Foo3934.Foo Foo3933.foo

    let tryGetFoo (foo: Foo3934) : Foo3933 option =
        match foo with
        | Foo3934.Foo foo -> Some foo
        | Foo3934.Bar -> None
