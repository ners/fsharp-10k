namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3134 =
    | Foo of Foo3133
    | Bar

[<RequireQualifiedAccess>]
module Foo3134 =
    let foo: Foo3134 = Foo3134.Foo Foo3133.foo

    let tryGetFoo (foo: Foo3134) : Foo3133 option =
        match foo with
        | Foo3134.Foo foo -> Some foo
        | Foo3134.Bar -> None
