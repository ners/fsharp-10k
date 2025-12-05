namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo360 =
    | Foo of Foo359
    | Bar

[<RequireQualifiedAccess>]
module Foo360 =
    let foo: Foo360 = Foo360.Foo Foo359.foo

    let tryGetFoo (foo: Foo360) : Foo359 option =
        match foo with
        | Foo360.Foo foo -> Some foo
        | Foo360.Bar -> None
