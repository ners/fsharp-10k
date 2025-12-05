namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3924 =
    | Foo of Foo3923
    | Bar

[<RequireQualifiedAccess>]
module Foo3924 =
    let foo: Foo3924 = Foo3924.Foo Foo3923.foo

    let tryGetFoo (foo: Foo3924) : Foo3923 option =
        match foo with
        | Foo3924.Foo foo -> Some foo
        | Foo3924.Bar -> None
