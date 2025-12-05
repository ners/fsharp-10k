namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3109 =
    | Foo of Foo3108
    | Bar

[<RequireQualifiedAccess>]
module Foo3109 =
    let foo: Foo3109 = Foo3109.Foo Foo3108.foo

    let tryGetFoo (foo: Foo3109) : Foo3108 option =
        match foo with
        | Foo3109.Foo foo -> Some foo
        | Foo3109.Bar -> None
