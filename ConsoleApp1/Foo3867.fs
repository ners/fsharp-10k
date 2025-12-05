namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3867 =
    | Foo of Foo3866
    | Bar

[<RequireQualifiedAccess>]
module Foo3867 =
    let foo: Foo3867 = Foo3867.Foo Foo3866.foo

    let tryGetFoo (foo: Foo3867) : Foo3866 option =
        match foo with
        | Foo3867.Foo foo -> Some foo
        | Foo3867.Bar -> None
