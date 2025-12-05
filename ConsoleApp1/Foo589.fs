namespace ConsoleApp1

[<RequireQualifiedAccess>]
type Foo589 =
    | Foo of Foo588
    | Bar

[<RequireQualifiedAccess>]
module Foo589 =
    let foo: Foo589 = Foo589.Foo Foo588.foo

    let tryGetFoo (foo: Foo589) : Foo588 option =
        match foo with
        | Foo589.Foo foo -> Some foo
        | Foo589.Bar -> None
