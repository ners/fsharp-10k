namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3525 =
    | Foo of Foo3524
    | Bar

[<RequireQualifiedAccess>]
module Foo3525 =
    let foo: Foo3525 = Foo3525.Foo Foo3524.foo

    let tryGetFoo (foo: Foo3525) : Foo3524 option =
        match foo with
        | Foo3525.Foo foo -> Some foo
        | Foo3525.Bar -> None
