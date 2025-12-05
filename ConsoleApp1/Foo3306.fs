namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3306 =
    | Foo of Foo3305
    | Bar

[<RequireQualifiedAccess>]
module Foo3306 =
    let foo: Foo3306 = Foo3306.Foo Foo3305.foo

    let tryGetFoo (foo: Foo3306) : Foo3305 option =
        match foo with
        | Foo3306.Foo foo -> Some foo
        | Foo3306.Bar -> None
