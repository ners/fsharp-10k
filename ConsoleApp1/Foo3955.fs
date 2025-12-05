namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3955 =
    | Foo of Foo3954
    | Bar

[<RequireQualifiedAccess>]
module Foo3955 =
    let foo: Foo3955 = Foo3955.Foo Foo3954.foo

    let tryGetFoo (foo: Foo3955) : Foo3954 option =
        match foo with
        | Foo3955.Foo foo -> Some foo
        | Foo3955.Bar -> None
