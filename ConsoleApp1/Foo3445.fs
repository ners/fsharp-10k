namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo3445 =
    | Foo of Foo3444
    | Bar

[<RequireQualifiedAccess>]
module Foo3445 =
    let foo: Foo3445 = Foo3445.Foo Foo3444.foo

    let tryGetFoo (foo: Foo3445) : Foo3444 option =
        match foo with
        | Foo3445.Foo foo -> Some foo
        | Foo3445.Bar -> None
