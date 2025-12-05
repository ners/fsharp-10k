namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo850 =
    | Foo of Foo849
    | Bar

[<RequireQualifiedAccess>]
module Foo850 =
    let foo: Foo850 = Foo850.Foo Foo849.foo

    let tryGetFoo (foo: Foo850) : Foo849 option =
        match foo with
        | Foo850.Foo foo -> Some foo
        | Foo850.Bar -> None
