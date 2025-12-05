namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3337 =
    | Foo of Foo3336
    | Bar

[<RequireQualifiedAccess>]
module Foo3337 =
    let foo: Foo3337 = Foo3337.Foo Foo3336.foo

    let tryGetFoo (foo: Foo3337) : Foo3336 option =
        match foo with
        | Foo3337.Foo foo -> Some foo
        | Foo3337.Bar -> None
